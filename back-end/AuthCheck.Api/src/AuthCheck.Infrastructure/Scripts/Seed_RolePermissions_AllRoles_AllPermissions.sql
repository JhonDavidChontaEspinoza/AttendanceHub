INSERT INTO "RolePermissions" ("RoleId", "PermissionId")
SELECT 
    r."Id", 
    p."Id"
FROM 
    auth_check."AspNetRoles" r
CROSS JOIN 
    "Permission" p
WHERE NOT EXISTS (
    SELECT 1 
    FROM "RolePermissions" rp 
    WHERE rp."RoleId" = r."Id" 
    AND rp."PermissionId" = p."Id"
);

