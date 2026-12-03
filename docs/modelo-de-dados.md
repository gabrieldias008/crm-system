# Modelo de Dados — CRM System

Base de dados: SQL Server (`CrmSystemDb`), gerida com EF Core (Code First).
Total: 10 tabelas de negócio (a `__EFMigrationsHistory` e a `sysdiagrams` são técnicas e não estão incluídas).

## Visão geral das relações

| Tabela filha | Coluna (FK) | Tabela pai | Obrigatória |
|---|---|---|---|
| Users | RoleId | Roles | Sim |
| Companies | AreaId | Areas | Sim |
| Companies | OwnerId | Users | Sim |
| Contacts | CompanyId | Companies | Sim |
| Opportunities | CompanyId | Companies | Sim |
| Opportunities | ContactId | Contacts | Não |
| Opportunities | OwnerId | Users | Sim |
| Opportunities | StageId | Stages | Sim |
| Interactions | CompanyId | Companies | Sim |
| Interactions | ContactId | Contacts | Não |
| Interactions | OpportunityId | Opportunities | Não |
| Interactions | UserId | Users | Sim |
| Interactions | InteractionTypeId | InteractionTypes | Sim |
| Tasks | AssignedToId | Users | Sim |
| Tasks | CompanyId | Companies | Não |
| Tasks | OpportunityId | Opportunities | Não |

## Tabelas

### Roles
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| RoleId | int | Não | PK |
| RoleName | nvarchar | Não | Gestor, Comercial |

### Users
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| UserId | int | Não | PK |
| RoleId | int | Não | FK → Roles |
| FullName | nvarchar | Não | |
| Email | nvarchar | Não | |
| PasswordHash | nvarchar | Não | Hash, nunca a password |
| IsActive | bit | Não | Soft delete |
| LastLogin | datetime2 | Sim | |
| CreatedAt | datetime2 | Não | |

### Areas
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| AreaId | int | Não | PK |
| AreaName | nvarchar | Não | |

### Companies
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| CompanyId | int | Não | PK |
| CompanyName | nvarchar | Não | |
| OwnerId | int | Não | FK → Users |
| AreaId | int | Não | FK → Areas |
| StreetAddress | nvarchar | Sim | |
| City | nvarchar | Sim | |
| PostalCode | nvarchar | Sim | |
| Country | nvarchar | Sim | |
| PhoneNumber | nvarchar | Sim | |
| Email | nvarchar | Sim | |
| Website | nvarchar | Sim | |
| IsActive | bit | Não | Soft delete |
| CreatedAt | datetime2 | Não | |

### Contacts
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| ContactId | int | Não | PK |
| CompanyId | int | Não | FK → Companies |
| FullName | nvarchar | Não | |
| JobTitle | nvarchar | Sim | |
| Email | nvarchar | Sim | |
| PhoneNumber | nvarchar | Sim | |
| IsPrimary | bit | Não | Contacto principal da empresa |
| IsActive | bit | Não | Soft delete |
| CreatedAt | datetime2 | Não | |

### Stages
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| StageId | int | Não | PK |
| Name | nvarchar | Não | |
| Position | int | Não | Ordem no pipeline |

### Opportunities
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| OpportunityId | int | Não | PK |
| Title | nvarchar | Não | |
| CompanyId | int | Não | FK → Companies |
| ContactId | int | Sim | FK → Contacts |
| OwnerId | int | Não | FK → Users |
| StageId | int | Não | FK → Stages (5 = ganha, 6 = perdida) |
| Amount | decimal | Não | Valor da oportunidade |
| ExpectedCloseDate | date | Sim | |
| ClosedAt | datetime2 | Sim | |
| Notes | nvarchar | Sim | |
| IsActive | bit | Não | Soft delete |
| CreatedAt | datetime2 | Não | |

### InteractionTypes
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| InteractionTypeId | int | Não | PK |
| Name | nvarchar | Não | |

### Interactions
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| InteractionId | int | Não | PK |
| CompanyId | int | Não | FK → Companies |
| ContactId | int | Sim | FK → Contacts |
| OpportunityId | int | Sim | FK → Opportunities |
| UserId | int | Não | FK → Users |
| InteractionTypeId | int | Não | FK → InteractionTypes |
| OccurredAt | datetime2 | Não | |
| Summary | nvarchar | Não | |
| CreatedAt | datetime2 | Não | |

### Tasks
| Coluna | Tipo | Nulo | Notas |
|---|---|---|---|
| TaskItemId | int | Não | PK |
| Title | nvarchar | Não | |
| Description | nvarchar | Sim | |
| DueDate | datetime2 | Não | |
| AssignedToId | int | Não | FK → Users |
| CompanyId | int | Sim | FK → Companies |
| OpportunityId | int | Sim | FK → Opportunities |
| IsCompleted | bit | Não | |
| CompletedAt | datetime2 | Sim | |
| CreatedAt | datetime2 | Não | |