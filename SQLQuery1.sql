CREATE VIEW vw_WizardWands AS
SELECT 
    w.Name, 
    w.House, 
    wd.CoreMaterial
FROM Wizards w
JOIN Wands wd ON w.WizardId = wd.WizardID;