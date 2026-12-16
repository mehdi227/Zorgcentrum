
-- =====================================
-- 1. TABEL ARTSEN
-- =====================================

CREATE TABLE Artsen (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Voornaam VARCHAR(50) NOT NULL,
    Achternaam VARCHAR(50) NOT NULL,
    Specialisatie VARCHAR(100),
    Riziv_Nummer VARCHAR(11) UNIQUE,
    Rijks_Register_Nummer VARCHAR(11) UNIQUE
);
GO


-- =====================================
-- 2. TABEL PATIENTEN
-- =====================================

CREATE TABLE Patienten (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Voornaam VARCHAR(50) NOT NULL,
    Achternaam VARCHAR(50) NOT NULL,
    Rijks_Register_Nummer VARCHAR(11) UNIQUE
);
GO


-- =====================================
-- 3. TABEL AFDELINGEN
-- =====================================

CREATE TABLE Afdelingen (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    AfdelingsNaam VARCHAR(100) NOT NULL,
    AfdelingsCode VARCHAR(20) NOT NULL UNIQUE
);
GO


-- =====================================
-- 4. TABEL ARTSEN-AFDELINGEN
-- =====================================

CREATE TABLE ArtsenAfdelingen (
    ArtsID INT NOT NULL,
    AfdelingID INT NOT NULL,

    PRIMARY KEY (ArtsID, AfdelingID),

    FOREIGN KEY (ArtsID) REFERENCES Artsen(ID),
    FOREIGN KEY (AfdelingID) REFERENCES Afdelingen(ID)
);
GO


-- =====================================
-- 5. TABEL PATIENTEN-AFDELINGEN
-- =====================================

CREATE TABLE PatientenAfdelingen (
    PatientID INT NOT NULL,
    AfdelingID INT NOT NULL,

    PRIMARY KEY (PatientID, AfdelingID),

    FOREIGN KEY (PatientID) REFERENCES Patienten(ID),
    FOREIGN KEY (AfdelingID) REFERENCES Afdelingen(ID)
);
GO


-- =====================================
-- 6. TABEL AFSPRAKEN
-- =====================================

CREATE TABLE Afspraken (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    AfspraakType VARCHAR(30) NOT NULL,
    Datum DATE NOT NULL,
    Tijd TIME NOT NULL,
    Duur INT NOT NULL,

    ArtsID INT NOT NULL,
    PatientID INT NOT NULL,
    AfdelingID INT NOT NULL,

    FOREIGN KEY (ArtsID) REFERENCES Artsen(ID),
    FOREIGN KEY (PatientID) REFERENCES Patienten(ID),
    FOREIGN KEY (AfdelingID) REFERENCES Afdelingen(ID),

    CHECK (AfspraakType IN ('Consultatie', 'Controle', 'Operatie')),
    CHECK (Duur > 0)
);
GO


-- =====================================
-- 7. TABEL CONSULTATIES
-- =====================================

CREATE TABLE Consultaties (
    ID INT PRIMARY KEY,

    FOREIGN KEY (ID)
        REFERENCES Afspraken(ID)
);
GO


-- =====================================
-- 8. TABEL CONTROLES
-- =====================================

CREATE TABLE Controles (
    ID INT PRIMARY KEY,
    ReferentieAfspraakID INT NOT NULL,

    FOREIGN KEY (ID)
        REFERENCES Afspraken(ID),

    FOREIGN KEY (ReferentieAfspraakID)
        REFERENCES Afspraken(ID),

    CHECK (ID <> ReferentieAfspraakID)
);
GO


-- =====================================
-- 9. TABEL OPERATIES
-- =====================================

CREATE TABLE Operaties (
    ID INT PRIMARY KEY,

    Beschrijving VARCHAR(500) NOT NULL,

    FOREIGN KEY (ID)
        REFERENCES Afspraken(ID)
);
GO
