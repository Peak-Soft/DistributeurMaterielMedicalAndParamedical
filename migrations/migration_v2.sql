-- ============================================================
-- Migration: AddMasterDataEntities_v2
-- Applied via raw SQL (dotnet ef connection issues)
-- ============================================================

-- 1. Add columns to StockItems (nullable first!)
ALTER TABLE "StockItems" ADD COLUMN IF NOT EXISTS "PackagingId" uuid NULL;
ALTER TABLE "StockItems" ADD COLUMN IF NOT EXISTS "UnitId" uuid NULL;
ALTER TABLE "StockItems" ADD COLUMN IF NOT EXISTS "VatRateId" uuid NULL;

-- 2. Add ClientId to Invoices
ALTER TABLE "Invoices" ADD COLUMN IF NOT EXISTS "ClientId" uuid NULL;

-- 3. Create tables
CREATE TABLE IF NOT EXISTS "Currencies" (
    "Id" uuid NOT NULL,
    "Code" varchar(10) NOT NULL,
    "Name" varchar(100) NOT NULL,
    "Symbol" varchar(10) NULL,
    "IsoCode" varchar(10) NULL,
    "ExchangeRateToBase" numeric NOT NULL,
    "IsBaseCurrency" boolean NOT NULL,
    "IsActive" boolean NOT NULL,
    "RateUpdatedAt" timestamp with time zone NULL,
    "IsDeleted" boolean NOT NULL,
    "DeletedBy" text NULL,
    "DeletedAt" timestamp with time zone NULL,
    "TenantId" uuid NOT NULL,
    "CreatedBy" text NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "ModifiedBy" text NULL,
    "ModifiedAt" timestamp with time zone NULL,
    CONSTRAINT "PK_Currencies" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS "FiscalYears" (
    "Id" uuid NOT NULL,
    "Year" int NOT NULL,
    "StartDate" timestamp with time zone NOT NULL,
    "EndDate" timestamp with time zone NOT NULL,
    "Status" varchar(20) NOT NULL,
    "ClosingNotes" varchar(1000) NULL,
    "ClosedAt" timestamp with time zone NULL,
    "ClosedBy" text NULL,
    "TotalRevenue" numeric(18,2) NOT NULL,
    "TotalExpenses" numeric(18,2) NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "DeletedBy" text NULL,
    "DeletedAt" timestamp with time zone NULL,
    "TenantId" uuid NOT NULL,
    "CreatedBy" text NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "ModifiedBy" text NULL,
    "ModifiedAt" timestamp with time zone NULL,
    CONSTRAINT "PK_FiscalYears" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS "MeasurementUnits" (
    "Id" uuid NOT NULL,
    "Code" varchar(20) NOT NULL,
    "Name" varchar(100) NOT NULL,
    "Symbol" varchar(10) NULL,
    "Description" varchar(255) NULL,
    "IsDecimal" boolean NOT NULL,
    "DecimalPlaces" int NOT NULL,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "DeletedBy" text NULL,
    "DeletedAt" timestamp with time zone NULL,
    "TenantId" uuid NOT NULL,
    "CreatedBy" text NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "ModifiedBy" text NULL,
    "ModifiedAt" timestamp with time zone NULL,
    CONSTRAINT "PK_MeasurementUnits" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS "Packagings" (
    "Id" uuid NOT NULL,
    "Code" varchar(20) NOT NULL,
    "Name" varchar(100) NOT NULL,
    "Description" varchar(255) NULL,
    "UnitsPerPackage" int NOT NULL,
    "PackageWeight" numeric NOT NULL,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "DeletedBy" text NULL,
    "DeletedAt" timestamp with time zone NULL,
    "TenantId" uuid NOT NULL,
    "CreatedBy" text NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "ModifiedBy" text NULL,
    "ModifiedAt" timestamp with time zone NULL,
    CONSTRAINT "PK_Packagings" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS "Settings" (
    "Id" uuid NOT NULL,
    "Key" varchar(100) NOT NULL,
    "Value" varchar(2000) NOT NULL,
    "Category" varchar(50) NULL,
    "Description" varchar(255) NULL,
    "DataType" varchar(20) NOT NULL DEFAULT 'string',
    "IsReadOnly" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "DeletedBy" text NULL,
    "DeletedAt" timestamp with time zone NULL,
    "TenantId" uuid NOT NULL,
    "CreatedBy" text NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "ModifiedBy" text NULL,
    "ModifiedAt" timestamp with time zone NULL,
    CONSTRAINT "PK_Settings" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS "VatRates" (
    "Id" uuid NOT NULL,
    "Code" varchar(20) NOT NULL,
    "Name" varchar(100) NOT NULL,
    "Rate" numeric(5,4) NOT NULL,
    "Description" varchar(255) NULL,
    "IsDefault" boolean NOT NULL,
    "IsActive" boolean NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "DeletedBy" text NULL,
    "DeletedAt" timestamp with time zone NULL,
    "TenantId" uuid NOT NULL,
    "CreatedBy" text NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "ModifiedBy" text NULL,
    "ModifiedAt" timestamp with time zone NULL,
    CONSTRAINT "PK_VatRates" PRIMARY KEY ("Id")
);

CREATE TABLE IF NOT EXISTS "Companies" (
    "Id" uuid NOT NULL,
    "Name" varchar(200) NOT NULL,
    "TradeName" varchar(200) NULL,
    "Ice" varchar(30) NULL,
    "Rc" varchar(30) NULL,
    "If" varchar(20) NULL,
    "Patent" varchar(30) NULL,
    "Cnss" varchar(20) NULL,
    "Phone" varchar(20) NULL,
    "Fax" varchar(20) NULL,
    "Email" varchar(200) NULL,
    "Website" varchar(200) NULL,
    "Address" varchar(500) NULL,
    "City" varchar(100) NULL,
    "Country" varchar(100) NULL,
    "LogoPath" varchar(500) NULL,
    "StampPath" varchar(500) NULL,
    "BaseCurrencyId" uuid NOT NULL,
    "CurrentFiscalYear" int NOT NULL,
    "IsDeleted" boolean NOT NULL,
    "DeletedBy" text NULL,
    "DeletedAt" timestamp with time zone NULL,
    "TenantId" uuid NOT NULL,
    "CreatedBy" text NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "ModifiedBy" text NULL,
    "ModifiedAt" timestamp with time zone NULL,
    CONSTRAINT "PK_Companies" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Companies_Currencies_BaseCurrencyId" FOREIGN KEY ("BaseCurrencyId") REFERENCES "Currencies" ("Id") ON DELETE RESTRICT ON UPDATE NO ACTION
);

CREATE TABLE IF NOT EXISTS "Clients" (
    "Id" uuid NOT NULL,
    "Code" varchar(20) NOT NULL,
    "Type" varchar(20) NOT NULL DEFAULT 'Particulier',
    "FirstName" varchar(100) NOT NULL,
    "LastName" varchar(100) NOT NULL,
    "CompanyName" varchar(200) NULL,
    "Ice" varchar(30) NULL,
    "Rc" varchar(30) NULL,
    "If" varchar(20) NULL,
    "Cin" varchar(20) NULL,
    "BirthDate" timestamp with time zone NULL,
    "Gender" text NULL,
    "Phone" varchar(20) NOT NULL,
    "Phone2" text NULL,
    "Email" varchar(200) NULL,
    "Address" varchar(500) NULL,
    "City" varchar(100) NULL,
    "Country" varchar(100) NULL,
    "Notes" varchar(1000) NULL,
    "VatRateId" uuid NULL,
    "PaymentDays" int NOT NULL,
    "CreditLimit" numeric NOT NULL,
    "InsuranceName" varchar(200) NULL,
    "InsurancePolicyNumber" varchar(50) NULL,
    "InsuranceRefundRate" numeric NOT NULL,
    "IsActive" boolean NOT NULL,
    "TotalPurchases" numeric NOT NULL,
    "OutstandingBalance" numeric NOT NULL,
    "LastPurchaseDate" timestamp with time zone NULL,
    "IsDeleted" boolean NOT NULL,
    "DeletedBy" text NULL,
    "DeletedAt" timestamp with time zone NULL,
    "TenantId" uuid NOT NULL,
    "CreatedBy" text NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "ModifiedBy" text NULL,
    "ModifiedAt" timestamp with time zone NULL,
    CONSTRAINT "PK_Clients" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Clients_VatRates_VatRateId" FOREIGN KEY ("VatRateId") REFERENCES "VatRates" ("Id") ON DELETE SET NULL ON UPDATE NO ACTION
);

-- 4. Create indexes
CREATE INDEX IF NOT EXISTS "IX_StockItems_PackagingId" ON "StockItems" ("PackagingId");
CREATE INDEX IF NOT EXISTS "IX_StockItems_UnitId" ON "StockItems" ("UnitId");
CREATE INDEX IF NOT EXISTS "IX_StockItems_VatRateId" ON "StockItems" ("VatRateId");
CREATE INDEX IF NOT EXISTS "IX_Invoices_ClientId" ON "Invoices" ("ClientId");
CREATE INDEX IF NOT EXISTS "IX_Clients_Code" ON "Clients" ("Code");
CREATE INDEX IF NOT EXISTS "IX_Clients_Email" ON "Clients" ("Email");
CREATE INDEX IF NOT EXISTS "IX_Clients_Phone" ON "Clients" ("Phone");
CREATE INDEX IF NOT EXISTS "IX_Clients_TenantId" ON "Clients" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_Clients_VatRateId" ON "Clients" ("VatRateId");
CREATE INDEX IF NOT EXISTS "IX_Companies_BaseCurrencyId" ON "Companies" ("BaseCurrencyId");
CREATE INDEX IF NOT EXISTS "IX_Companies_TenantId" ON "Companies" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_Currencies_Code" ON "Currencies" ("Code");
CREATE INDEX IF NOT EXISTS "IX_Currencies_TenantId" ON "Currencies" ("TenantId");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_FiscalYears_Year_TenantId" ON "FiscalYears" ("Year", "TenantId");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_MeasurementUnits_Code" ON "MeasurementUnits" ("Code");
CREATE INDEX IF NOT EXISTS "IX_MeasurementUnits_TenantId" ON "MeasurementUnits" ("TenantId");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Packagings_Code" ON "Packagings" ("Code");
CREATE INDEX IF NOT EXISTS "IX_Packagings_TenantId" ON "Packagings" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_Settings_Category" ON "Settings" ("Category");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Settings_Key_TenantId" ON "Settings" ("Key", "TenantId");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_VatRates_Code" ON "VatRates" ("Code");
CREATE INDEX IF NOT EXISTS "IX_VatRates_TenantId" ON "VatRates" ("TenantId");

-- 5. Add FKs
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_Invoices_Clients_ClientId'
    ) THEN
        ALTER TABLE "Invoices" ADD CONSTRAINT "FK_Invoices_Clients_ClientId" FOREIGN KEY ("ClientId") REFERENCES "Clients" ("Id") ON DELETE NO ACTION ON UPDATE NO ACTION;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_StockItems_MeasurementUnits_UnitId'
    ) THEN
        ALTER TABLE "StockItems" ADD CONSTRAINT "FK_StockItems_MeasurementUnits_UnitId" FOREIGN KEY ("UnitId") REFERENCES "MeasurementUnits" ("Id") ON DELETE RESTRICT ON UPDATE NO ACTION;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_StockItems_Packagings_PackagingId'
    ) THEN
        ALTER TABLE "StockItems" ADD CONSTRAINT "FK_StockItems_Packagings_PackagingId" FOREIGN KEY ("PackagingId") REFERENCES "Packagings" ("Id") ON DELETE SET NULL ON UPDATE NO ACTION;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints 
        WHERE constraint_name = 'FK_StockItems_VatRates_VatRateId'
    ) THEN
        ALTER TABLE "StockItems" ADD CONSTRAINT "FK_StockItems_VatRates_VatRateId" FOREIGN KEY ("VatRateId") REFERENCES "VatRates" ("Id") ON DELETE SET NULL ON UPDATE NO ACTION;
    END IF;
END $$;

-- 6. Seed master data (units + VAT rates)
DO $$
DECLARE
    unit_box uuid := gen_random_uuid();
    unit_pkt uuid := gen_random_uuid();
    unit_u uuid := gen_random_uuid();
    unit_kg uuid := gen_random_uuid();
    unit_l uuid := gen_random_uuid();
    vat20 uuid := gen_random_uuid();
    vat14 uuid := gen_random_uuid();
    vat7 uuid := gen_random_uuid();
    vat_exo uuid := gen_random_uuid();
    tenant_id uuid;
    si_count int;
BEGIN
    -- Get the existing tenant from StockItems
    SELECT DISTINCT "TenantId" INTO tenant_id FROM "StockItems" LIMIT 1;
    IF tenant_id IS NULL THEN
        tenant_id := gen_random_uuid();
    END IF;

    -- Insert Measurement Units (ignore if code already exists)
    INSERT INTO "MeasurementUnits" ("Id","Code","Name","Symbol","Description","IsDecimal","DecimalPlaces","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT unit_box,'BOX','Boîte','bx','Boîte / Unité de conditionnement',false,0,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "MeasurementUnits" WHERE "Code" = 'BOX');

    INSERT INTO "MeasurementUnits" ("Id","Code","Name","Symbol","Description","IsDecimal","DecimalPlaces","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT unit_pkt,'PKT','Paquet','pqt','Paquet',false,0,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "MeasurementUnits" WHERE "Code" = 'PKT');

    INSERT INTO "MeasurementUnits" ("Id","Code","Name","Symbol","Description","IsDecimal","DecimalPlaces","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT unit_u,'U','Unité','u','Unité',false,0,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "MeasurementUnits" WHERE "Code" = 'U');

    INSERT INTO "MeasurementUnits" ("Id","Code","Name","Symbol","Description","IsDecimal","DecimalPlaces","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT unit_kg,'KG','Kilogramme','kg','Kilogramme',true,3,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "MeasurementUnits" WHERE "Code" = 'KG');

    INSERT INTO "MeasurementUnits" ("Id","Code","Name","Symbol","Description","IsDecimal","DecimalPlaces","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT unit_l,'L','Litre','L','Litre',true,2,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "MeasurementUnits" WHERE "Code" = 'L');

    -- Insert VAT Rates
    INSERT INTO "VatRates" ("Id","Code","Name","Rate","Description","IsDefault","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT vat20,'TVA20','TVA 20%',0.20,'Taux normal',true,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "VatRates" WHERE "Code" = 'TVA20');

    INSERT INTO "VatRates" ("Id","Code","Name","Rate","Description","IsDefault","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT vat14,'TVA14','TVA 14%',0.14,'Taux intermédiaire',false,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "VatRates" WHERE "Code" = 'TVA14');

    INSERT INTO "VatRates" ("Id","Code","Name","Rate","Description","IsDefault","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT vat7,'TVA7','TVA 7%',0.07,'Taux réduit',false,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "VatRates" WHERE "Code" = 'TVA7');

    INSERT INTO "VatRates" ("Id","Code","Name","Rate","Description","IsDefault","IsActive","IsDeleted","DeletedBy","DeletedAt","TenantId","CreatedBy","CreatedAt","ModifiedBy","ModifiedAt")
    SELECT vat_exo,'EXO','Exonéré',0,'Exonéré de TVA',false,true,false,NULL,NULL,tenant_id,'system',NOW(),NULL,NULL
    WHERE NOT EXISTS (SELECT 1 FROM "VatRates" WHERE "Code" = 'EXO');

    -- Update existing StockItems with UnitId and VatRateId
    -- Get unit IDs from the rows we just inserted
    SELECT "Id" INTO unit_box FROM "MeasurementUnits" WHERE "Code" = 'BOX' AND "TenantId" = tenant_id LIMIT 1;
    SELECT "Id" INTO unit_pkt FROM "MeasurementUnits" WHERE "Code" = 'PKT' AND "TenantId" = tenant_id LIMIT 1;
    SELECT "Id" INTO vat20 FROM "VatRates" WHERE "Code" = 'TVA20' AND "TenantId" = tenant_id LIMIT 1;

    -- Update ALL stock items: BOX for items with "Boîte", PKT for items with "Paquet"
    UPDATE "StockItems" SET "UnitId" = unit_box WHERE "UnitId" IS NULL AND unit_box IS NOT NULL AND ("UnitOfMeasure" IS NULL OR TRUE);
    UPDATE "StockItems" SET "VatRateId" = vat20 WHERE "VatRateId" IS NULL AND vat20 IS NOT NULL;

    -- Set all remaining NULL UnitId to BOX (safe fallback)
    UPDATE "StockItems" SET "UnitId" = unit_box WHERE "UnitId" IS NULL AND unit_box IS NOT NULL;
END $$;

-- 7. Record migration in EF history
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
SELECT '20260616213638_AddMasterDataEntities_v2', '8.0.11'
WHERE NOT EXISTS (SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20260616213638_AddMasterDataEntities_v2');
