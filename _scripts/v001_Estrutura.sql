-- =========================
-- Schema: Application
-- =========================
If Not Exists (Select * From Sys.Schemas Where Name = 'Application')
Begin
	Exec('Create Schema Application')
End
Go

-- =========================
-- Tabela: Usuario
-- =========================
If Not Exists (Select * From Information_Schema.Tables Where Table_Schema = 'Application' And Table_Name = 'Usuario')
Begin
	Create Table Application.Usuario
	(
		Id Int Identity(1,1) Not Null,
		TokenId UniqueIdentifier Constraint DfUsuario_TokenId Default (NewId()) Not Null,
		Nome Varchar(256) Not Null,
		IdUsuarioCriacao Int Not Null,
		DataCriacao DateTime Not Null,
		IdUsuarioAtualizacao Int Not Null,
		DataAtualizacao DateTime Not Null,
		Constraint PkUsuario Primary Key (Id),
		Constraint FkUsuario_x_UsuarioCriacao Foreign Key (IdUsuarioCriacao) References Application.Usuario(Id),
		Constraint FkUsuario_x_UsuarioAtualizacao Foreign Key (IdUsuarioAtualizacao) References Application.Usuario(Id)
	)
End
Go

-- =========================
-- Tabela: Status
-- =========================
If Not Exists (Select * From Information_Schema.Tables Where Table_Schema = 'Application' And Table_Name = 'Status')
Begin
	Create Table Application.Status
	(
		Id Int Identity(1,1) Not Null,
		TokenId UniqueIdentifier Constraint DfStatus_TokenId Default (NewId()) Not Null,
		Nome Varchar(256) Not Null,
		Descricao Varchar(1024) Null,
		IdUsuarioCriacao Int Not Null,
		DataCriacao DateTime Not Null,
		IdUsuarioAtualizacao Int Not Null,
		DataAtualizacao DateTime Not Null,
		Constraint PkStatus Primary Key (Id),
		Constraint FkStatus_x_UsuarioCriacao Foreign Key (IdUsuarioCriacao) References Application.Usuario(Id),
		Constraint FkStatus_x_UsuarioAtualizacao Foreign Key (IdUsuarioAtualizacao) References Application.Usuario(Id)
	)
End
Go

-- =========================
-- Tabela: TodoItem
-- =========================
If Not Exists (Select * From Information_Schema.Tables Where Table_Schema = 'Application' And Table_Name = 'TodoItem')
Begin
	Create Table Application.TodoItem
	(
		Id Int Identity(1,1) Not Null,
		TokenId UniqueIdentifier Constraint DfTodoItem_TokenId Default (NewId()) Not Null,
		Nome Varchar(512) Not Null,
		Descricao Varchar(2048) Null,
		IdStatus Int Not Null,
		Excluido Bit Constraint DfTodoItem_Excluido Default (0) Not Null,
		IdUsuarioCriacao Int Not Null,
		DataCriacao DateTime Not Null,
		IdUsuarioAtualizacao Int Not Null,
		DataAtualizacao DateTime Not Null,
		Constraint PkTodoItem Primary Key (Id),
		Constraint FkTodoItem_x_Status Foreign Key (IdStatus) References Application.Status(Id),
		Constraint FkTodoItem_x_UsuarioCriacao Foreign Key (IdUsuarioCriacao) References Application.Usuario(Id),
		Constraint FkTodoItem_x_UsuarioAtualizacao Foreign Key (IdUsuarioAtualizacao) References Application.Usuario(Id)
	)
End
Go

-- =========================
-- Seed: Usuario "Sistema" (Id = 1, auto-referenciado)
-- =========================
If Not Exists (Select 1 From Application.Usuario Where Id = 1)
Begin
	Set Identity_Insert Application.Usuario On

	Insert Into Application.Usuario (Id, Nome, IdUsuarioCriacao, DataCriacao, IdUsuarioAtualizacao, DataAtualizacao)
	Values (1, 'Sistema', 1, GetDate(), 1, GetDate())

	Set Identity_Insert Application.Usuario Off
End
Go

-- =========================
-- Seed: Status (1 = Pendente, 2 = Concluído)
-- =========================
If Not Exists (Select 1 From Application.Status)
Begin
	Set Identity_Insert Application.Status On

	Insert Into Application.Status (Id, Nome, Descricao, IdUsuarioCriacao, DataCriacao, IdUsuarioAtualizacao, DataAtualizacao)
	Values
		(1, 'Pendente',  'Tarefa ainda não iniciada ou em andamento', 1, GetDate(), 1, GetDate()),
		(2, 'Concluído', 'Tarefa finalizada',                         1, GetDate(), 1, GetDate())

	Set Identity_Insert Application.Status Off
End
Go
