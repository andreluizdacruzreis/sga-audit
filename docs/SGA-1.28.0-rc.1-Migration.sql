-- SGA 1.28.0-rc.1 — Não conformidades de controles
-- Execute o arquivo INTEIRO no banco de HOMOLOGAÇÃO após uma cópia de segurança.
-- Em caso de erro: execute ROLLBACK; separadamente e investigue o PRIMEIRO erro.
-- Não insira o histórico do EF manualmente. Arquivo UTF-8 sem BOM.
START TRANSACTION;
SELECT pg_advisory_xact_lock(734719056);
DO $SGA$
BEGIN
 IF to_regclass('public."__EFMigrationsHistory"') IS NULL THEN
  RAISE EXCEPTION 'Banco sem histórico: utilize o SQL acumulado desta versão.';
 END IF;
 IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId"='20261025010354_AddComplianceControlMatrix') THEN
  RAISE EXCEPTION 'Pré-requisito ausente: AddComplianceControlMatrix (1.27). Utilize o SQL acumulado.';
 END IF;
END $SGA$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE TABLE sga.control_findings (
        "Id" uuid NOT NULL,
        "ControlId" uuid NOT NULL,
        "AssessmentId" uuid NOT NULL,
        "ProblemId" uuid NOT NULL,
        "SourceResult" character varying(30) NOT NULL,
        "SourceProofHash" character varying(64) NOT NULL,
        "Expected" character varying(1800) NOT NULL,
        "Observed" character varying(1800) NOT NULL,
        "DueOn" date NOT NULL,
        "ReassessmentId" uuid,
        "ReassessmentProblemCycle" integer,
        "LinkedBy" uuid,
        "LinkedAt" timestamp with time zone,
        "FollowUpReason" character varying(4000) NOT NULL,
        "Revision" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "CreatedBy" text NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "UpdatedBy" text,
        CONSTRAINT "PK_control_findings" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_finding_followup" CHECK (("ReassessmentId" IS NULL AND "ReassessmentProblemCycle" IS NULL AND "LinkedBy" IS NULL AND "LinkedAt" IS NULL) OR ("ReassessmentId" IS NOT NULL AND "ReassessmentProblemCycle" IS NOT NULL AND "ReassessmentProblemCycle" > 0 AND "LinkedBy" IS NOT NULL AND "LinkedAt" IS NOT NULL)),
        CONSTRAINT "CK_finding_source" CHECK ("SourceResult" IN ('Partial','NotMet')),
        CONSTRAINT "FK_control_findings_compliance_controls_ControlId" FOREIGN KEY ("ControlId") REFERENCES sga.compliance_controls ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_findings_control_assessments_AssessmentId" FOREIGN KEY ("AssessmentId") REFERENCES sga.control_assessments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_findings_control_assessments_ReassessmentId" FOREIGN KEY ("ReassessmentId") REFERENCES sga.control_assessments ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_findings_problem_records_ProblemId" FOREIGN KEY ("ProblemId") REFERENCES sga.problem_records ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_control_findings_users_LinkedBy" FOREIGN KEY ("LinkedBy") REFERENCES sga.users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE UNIQUE INDEX "IX_control_findings_AssessmentId" ON sga.control_findings ("AssessmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE INDEX "IX_control_findings_ControlId_DueOn" ON sga.control_findings ("ControlId", "DueOn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE INDEX "IX_control_findings_LinkedBy" ON sga.control_findings ("LinkedBy");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE UNIQUE INDEX "IX_control_findings_ProblemId" ON sga.control_findings ("ProblemId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    CREATE INDEX "IX_control_findings_ReassessmentId" ON sga.control_findings ("ReassessmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261025111733_AddControlFindings') THEN
    INSERT INTO public."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261025111733_AddControlFindings', '10.0.12');
    END IF;
END $EF$;

COMMIT;
