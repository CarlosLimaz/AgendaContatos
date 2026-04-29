INSERT INTO Users (Nome, Email, PasswordHash, Ativo, DataCriacao, RoleId, GroupId)
VALUES 
('Administrador Sistema', 'admin@local.com', '123456', 1, GETDATE(), 1, 1),

('Gestor Comercial', 'gestor@local.com', '123456', 1, GETDATE(), 2, 1),

('Colaborador Tecnico', 'colab@local.com', '123456', 1, GETDATE(), 3, 2);

DELETE FROM Users;