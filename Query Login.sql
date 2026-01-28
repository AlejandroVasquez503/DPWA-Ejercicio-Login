CREATE DATABASE LoginDB;
 
USE LoginDB;

CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Usuario NVARCHAR(50) NOT NULL UNIQUE,
    Clave  NVARCHAR(50) NOT NULL
);
GO

INSERT INTO Usuario (Usuario, Clave)
VALUES ('admin', 'abc'),
       ('alejandro', 'abc');
GO


select * from Usuario