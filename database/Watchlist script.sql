use master 
go
drop database if exists watchlist_prac
create database watchlist_prac
go

use watchlist_prac
go
ALTER DATABASE SCOPED CONFIGURATION SET IDENTITY_CACHE = OFF;
GO

create table tipo(
	idTipo char(3) not null primary key,
	nombre varchar(30) not null
)
go

insert into tipo values
('T01', 'Película'),
('T02', 'Serie')
go

create table estado(
	idEstado char(3) not null primary key,
	nombre varchar(20) not null
)
go

insert into estado values
('E01', 'Pendiente'),
('E02', 'Viendo'),
('E03', 'Terminado')
go

create table contenido (
	idCont int identity primary key,
	titulo varchar(100) not null,
	idTipo char(3) not null foreign key references tipo(idTipo),
	idEstado char(3) not null foreign key references estado(idEstado),
	calificacion int check (calificacion between 0 and 10),
	comentarios varchar(255),
    foto varchar(255)
)
go

-- create
create or alter procedure pa_crearCont 
    @titulo varchar(100),
    @idTipo char(3),
    @idEstado char(3),
    @calificacion int = null,
    @comentarios varchar(255) = null,
    @foto varchar(255) = null

as 
begin
    insert into contenido (titulo, idTipo, idEstado, calificacion, comentarios, foto)
    values (@titulo, @idTipo, @idEstado, @calificacion, @comentarios, @foto)
end
go

-- read
create or alter procedure pa_listarCont 
as 
begin
    select idCont, titulo, idTipo, idEstado, calificacion, comentarios, foto
    from contenido
end
go

create or alter procedure pa_buscarContPorTitulo
    @titulo varchar(100)
as 
begin
    select c.idCont, c.titulo, t.nombre as Tipo, e.nombre as Estado, c.calificacion, c.comentarios, c.foto
    from contenido c
    inner join estado e on e.idEstado = c.idEstado
    inner join tipo t on t.idTipo = c.idTipo
    where c.titulo LIKE '%' + @titulo + '%'
end
go

create or alter procedure pa_listarTipos
as
begin
    select idTipo, nombre from tipo
end
go

create or alter procedure pa_listarEstados
as
begin
    select idEstado, nombre from estado
end
go

-- update
create or alter procedure pa_actualizarCont 
    @idCont int, 
    @titulo varchar(100),
    @idTipo char(3),
    @idEstado char(3),
    @calificacion int = null, 
    @comentarios varchar(255) = null,
    @foto varchar(255) = null
as 
begin
    update contenido 
    set 
        titulo = @titulo,
        idTipo = @idTipo,
        idEstado = @idEstado,
        calificacion = @calificacion,
        comentarios = @comentarios,
        foto = @foto
    where idCont = @idCont
end
go

-- delete
create or alter procedure pa_eliminarCont 
    @idCont int
as 
begin
    delete from contenido
    where idCont = @idCont
end
go