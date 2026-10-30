namespace SGA.Domain.Enums;

public enum UserStatus { PendingActivation = 1, Active = 2, Inactive = 3, OnLeave = 4, Suspended = 5 }
public enum EmploymentType { Employee = 1, Contractor = 2, ThirdParty = 3, Intern = 4 }
public enum AssetKind { System = 1, Resource = 2 }
public enum AssetOrigin { Internal = 1, ThirdParty = 2 }
public enum Criticality { Low = 1, Medium = 2, High = 3, Critical = 4 }
public enum AccessProfileKind { Standard = 1, Privileged = 2, Temporary = 3 }
public enum PermissionEffect { Allow = 1, Deny = 2 }
public enum AccessRequestStatus { Draft = 1, PendingApproval = 2, Approved = 3, Rejected = 4, Provisioned = 5, Revoked = 6, Cancelled = 7 }
public enum ApprovalDecision { Pending = 1, Approved = 2, Rejected = 3 }
