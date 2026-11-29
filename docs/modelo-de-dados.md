###### Modelo de dados do CRM



Base de dados SQL Server com 10 tabelas. PK = chave primária, FK = chave estrangeira. NULL = o campo pode ficar vazio.



###### Relações principais


- Role 1:N Users

\- Users 1:N Companies (responsável)

\- Areas 1:N Companies

\- Companies 1:N Contacts

\- Companies 1:N Opportunities

\- Contacts 1:N Opportunities (opcional)

\- Users 1:N Opportunities (responsável)

\- Stages 1:N Opportunities

\- Users 1:N Tasks (atribuída a)

\- Companies 1:N Tasks (opcional)

\- Opportunities 1:N Tasks (opcional)

\- Companies 1:N Interactions

\- Contacts 1:N Interactions (opcional)

\- Opportunities 1:N Interactions (opcional)

\- Users 1:N Interactions (quem registou)

\- InteractionTypes 1:N Interactions



Users

---

| Campo | Tipo | Notas |

|---|---|---|

| UserID | int | PK |

| Email | nvarchar(255) | UNIQUE |

| PasswordHash | nvarchar(255) | hash da password |

| FullName | nvarchar(255) | |

| RoleID | int | FK, Roles |

| LastLogin | datetime2 | NULL |

| Deactivated | bit | |

| CreatedAt | datetime2 | |



Roles

---

| Campo | Tipo | Notas |

|---|---|---|

| RoleID | int | PK |

| Name | nvarchar(50) | Gestor, Comercial |



###### Areas


| Campo | Tipo | Notas |

|---|---|---|

| AreaID | int | PK |

| Name | nvarchar(100) | lista fechada, inclui "Outro" |



Companies

---

| Campo | Tipo | Notas |

|---|---|---|

| CompanyID | int | PK |

| CompanyName | nvarchar(255) | |

| OwnerID | int | FK, Users |

| AreaID | int | FK, Areas |

| Street | nvarchar(255) | NULL |

| PostalCode | nvarchar(20) | NULL |

| City | nvarchar(100) | NULL |

| Country | nvarchar(100) | NULL |

| Phone | nvarchar(30) | NULL |

| Email | nvarchar(255) | NULL |

| Website | nvarchar(255) | NULL |

| RegisteredAt | datetime2 | |

| Deactivated | bit | arquivar em vez de apagar |



Contacts

---

| Campo | Tipo | Notas |

|---|---|---|

| ContactID | int | PK |

| CompanyID | int | FK, Companies |

| FullName | nvarchar(255) | |

| JobTitle | nvarchar(100) | NULL |

| Email | nvarchar(255) | NULL |

| Phone | nvarchar(30) | NULL |

| IsPrimary | bit | contacto principal da empresa |

| Deactivated | bit | |

| CreatedAt | datetime2 | |



Stages

---

| Campo | Tipo | Notas |

|---|---|---|

| StageID | int | PK |

| Name | nvarchar(50) | Novo, Contactado, Proposta, Negociação, Ganho, Perdido |

| Position | int | ordem das fases |



###### Opportunities


| Campo | Tipo | Notas |

|---|---|---|

| OpportunityID | int | PK |

| Title | nvarchar(255) | |

| CompanyID | int | FK, Companies |

| ContactID | int | FK, Contacts, NULL |

| OwnerID | int | FK, Users |

| StageID | int | FK, Stages |

| Value | decimal(18,2) | |

| ExpectedCloseDate | date | NULL |

| ClosedAt | datetime2 | NULL |

| Notes | nvarchar(max) | NULL |

| CreatedAt | datetime2 | |

| Deactivated | bit | |



Regra: o contacto de uma oportunidade tem de pertencer à mesma empresa (validado no código).



Tasks

---

| Campo | Tipo | Notas |

|---|---|---|

| TaskID | int | PK |

| Title | nvarchar(255) | |

| Description | nvarchar(max) | NULL |

| DueDate | datetime2 | |

| AssignedToID | int | FK, Users |

| CompanyID | int | FK, Companies, NULL |

| OpportunityID | int | FK, Opportunities, NULL |

| IsCompleted | bit | |

| CompletedAt | datetime2 | NULL |

| CreatedAt | datetime2 | |



###### InteractionTypes


| Campo | Tipo | Notas |

|---|---|---|

| InteractionTypeID | int | PK |

| Name | nvarchar(50) | Chamada, Email, Reunião, Nota |



Interactions

---

| Campo | Tipo | Notas |

|---|---|---|

| InteractionID | int | PK |

| CompanyID | int | FK, Companies |

| ContactID | int | FK, Contacts, NULL |

| OpportunityID | int | FK, Opportunities, NULL |

| UserID | int | FK, Users (quem registou) |

| InteractionTypeID | int | FK, InteractionTypes |

| OccurredAt | datetime2 | quando aconteceu |

| Summary | nvarchar(max) | |

| CreatedAt | datetime2 | quando foi registado |



Regra: o último contacto de uma empresa é a data mais recente em Interactions, ignorando as de tipo "Nota".

