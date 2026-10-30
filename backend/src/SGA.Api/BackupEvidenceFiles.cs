using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using PdfSharp.Drawing;
using PdfSharp.Pdf.IO;
namespace SGA.Api;

public static class BackupEvidenceFiles
{
    public const int MaxBytes=10*1024*1024;
    public const int MaxFilesPerRecord=20;
    public const int MaxTotalBytesPerRecord=100*1024*1024;
    private static readonly string[] Extensions=[".pdf",".png",".jpg",".jpeg",".txt",".log",".csv"];
    public static string Hash(byte[] content)=>Convert.ToHexString(SHA256.HashData(content));
    public static string FileName(string name)
    {
        var value=name.Normalize(NormalizationForm.FormC).Trim();
        if(value.Length is <1 or >160||value.Any(c=>char.IsControl(c)||"<>:\"/\\|?*".Contains(c))||value.EndsWith('.')||!Extensions.Contains(Path.GetExtension(value).ToLowerInvariant()))
            throw new InvalidDataException("Use nome de até 160 caracteres e formato PDF, PNG, JPG, JPEG, TXT, LOG ou CSV, sem caracteres de caminho.");
        return value;
    }
    public static string Validate(string fileName,byte[] content)
    {
        if(content.Length is <1 or >MaxBytes)throw new InvalidDataException("O arquivo deve ter conteúdo e no máximo 10 MiB.");
        var extension=Path.GetExtension(FileName(fileName)).ToLowerInvariant();
        try
        {
            if(extension==".pdf")
            {
                if(content.Length<8||!content.AsSpan(0,5).SequenceEqual("%PDF-"u8))throw new InvalidDataException("O conteúdo não corresponde a um PDF.");
                using var stream=new MemoryStream(content,false);using var pdf=PdfReader.Open(stream,PdfDocumentOpenMode.Import);
                if(pdf.PageCount is <1 or >100)throw new InvalidDataException("O PDF deve conter de 1 a 100 páginas.");
                return "application/pdf";
            }
            if(extension is ".png" or ".jpg" or ".jpeg")
            {
                if(extension==".png")
                {
                    ReadOnlySpan<byte> signature=[137,80,78,71,13,10,26,10];
                    if(content.Length<33||!content.AsSpan(0,8).SequenceEqual(signature)||!content.AsSpan(12,4).SequenceEqual("IHDR"u8))throw new InvalidDataException("O conteúdo não corresponde a um PNG.");
                    Dimensions(BinaryPrimitives.ReadUInt32BigEndian(content.AsSpan(16,4)),BinaryPrimitives.ReadUInt32BigEndian(content.AsSpan(20,4)));
                }
                else
                {
                    if(content.Length<4||content[0]!=255||content[1]!=216||content[^2]!=255||content[^1]!=217)throw new InvalidDataException("O conteúdo não corresponde a um JPEG completo.");
                    var found=false;var p=2;
                    while(p<content.Length-2)
                    {
                        if(content[p++]!=255)break;
                        while(p<content.Length&&content[p]==255)p++;
                        if(p>=content.Length)break;var marker=content[p++];
                        if(marker is 0xD8 or 0xD9 or 0x01||marker is >=0xD0 and <=0xD7)continue;
                        if(marker==0xDA)break;
                        if(p+2>content.Length)break;var length=BinaryPrimitives.ReadUInt16BigEndian(content.AsSpan(p,2));
                        if(length<2||p+length>content.Length)break;
                        if(marker is 0xC0 or 0xC1 or 0xC2 or 0xC3 or 0xC5 or 0xC6 or 0xC7 or 0xC9 or 0xCA or 0xCB or 0xCD or 0xCE or 0xCF)
                        {if(length<8)break;Dimensions(BinaryPrimitives.ReadUInt16BigEndian(content.AsSpan(p+5,2)),BinaryPrimitives.ReadUInt16BigEndian(content.AsSpan(p+3,2)));found=true;break;}
                        p+=length;
                    }
                    if(!found)throw new InvalidDataException("Não foi possível identificar as dimensões do JPEG.");
                }
                using var stream=new MemoryStream(content,0,content.Length,false,true);using var image=XImage.FromStream(stream);
                Dimensions((uint)image.PixelWidth,(uint)image.PixelHeight);
                return extension==".png"?"image/png":"image/jpeg";
            }
            string text;
            if(content.Length>=2&&content[0]==255&&content[1]==254)text=new UnicodeEncoding(false,true,true).GetString(content,2,content.Length-2);
            else if(content.Length>=2&&content[0]==254&&content[1]==255)text=new UnicodeEncoding(true,true,true).GetString(content,2,content.Length-2);
            else text=new UTF8Encoding(false,true).GetString(content);
            if(string.IsNullOrWhiteSpace(text)||text.Any(c=>c=='\0'||char.IsControl(c)&&c is not ('\r' or '\n' or '\t' or '\f')))
                throw new InvalidDataException("O arquivo deve conter texto legível em UTF-8 ou UTF-16 com BOM.");
            return extension==".csv"?"text/csv":"text/plain";
        }
        catch(InvalidDataException){throw;}
        catch(Exception e)when(e is PdfReaderException or ArgumentException or InvalidOperationException or FormatException or IOException or NotSupportedException or OverflowException or IndexOutOfRangeException)
        {throw new InvalidDataException("Não foi possível ler esse arquivo. Confira o formato e, no caso de PDF, retire a senha de abertura.",e);}
    }
    private static void Dimensions(uint width,uint height)
    {
        if(width==0||height==0||width>25000||height>25000||(long)width*height>25000000)
            throw new InvalidDataException("A imagem deve ter até 25 milhões de pixels. Reduza as dimensões da captura.");
    }
}
