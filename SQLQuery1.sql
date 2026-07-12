USE HogwartsDB;
GO
CREATE PROCEDURE sp_GetWizardsByHouse
    @House NVARCHAR(20)
AS
BEGIN
    SELECT * FROM Wizards 
    WHERE House = @House;
END;