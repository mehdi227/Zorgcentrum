
-- =====================================
-- 1. TABEL ARTSEN
-- =====================================

CREATE TABLE Artsen (
    ArtsID INT IDENTITY(1,1) PRIMARY KEY,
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
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    Voornaam VARCHAR(50) NOT NULL,
    Achternaam VARCHAR(50) NOT NULL,
    Rijks_Register_Nummer VARCHAR(11) UNIQUE
);
GO


-- =====================================
-- 3. TABEL AFDELINGEN
-- =====================================

CREATE TABLE Afdelingen (
    AfdelingID INT IDENTITY(1,1) PRIMARY KEY,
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

    FOREIGN KEY (ArtsID) REFERENCES Artsen(ArtsID),
    FOREIGN KEY (AfdelingID) REFERENCES Afdelingen(AfdelingID)
);
GO


-- =====================================
-- 5. TABEL PATIENTEN-AFDELINGEN
-- =====================================

CREATE TABLE PatientenAfdelingen (
    PatientID INT NOT NULL,
    AfdelingID INT NOT NULL,

    PRIMARY KEY (PatientID, AfdelingID),

    FOREIGN KEY (PatientID) REFERENCES Patienten(PatientID),
    FOREIGN KEY (AfdelingID) REFERENCES Afdelingen(AfdelingID)
);
GO


-- =====================================
-- 6. TABEL AFSPRAKEN
-- =====================================

CREATE TABLE Afspraken (
    AfspraakID INT IDENTITY(1,1) PRIMARY KEY,
    AfspraakType VARCHAR(30) NOT NULL,
    Datum DATE NOT NULL,
    Tijd TIME NOT NULL,
    Duur INT NOT NULL,

    ArtsID INT NOT NULL,
    PatientID INT NOT NULL,
    AfdelingID INT NOT NULL,

    FOREIGN KEY (ArtsID) REFERENCES Artsen(ArtsID),
    FOREIGN KEY (PatientID) REFERENCES Patienten(PatientID),
    FOREIGN KEY (AfdelingID) REFERENCES Afdelingen(AfdelingID),

    CHECK (AfspraakType IN ('Consultatie', 'Controle', 'Operatie')),
    CHECK (Duur > 0)
);
GO


-- =====================================
-- 7. TABEL CONSULTATIES
-- =====================================

CREATE TABLE Consultaties (
    AfspraakID INT PRIMARY KEY,

    FOREIGN KEY (AfspraakID)
        REFERENCES Afspraken(AfspraakID)
);
GO


-- =====================================
-- 8. TABEL CONTROLES
-- =====================================

CREATE TABLE Controles (
    AfspraakID INT PRIMARY KEY,
    ReferentieAfspraakID INT NOT NULL,

    FOREIGN KEY (AfspraakID)
        REFERENCES Afspraken(AfspraakID),

    FOREIGN KEY (ReferentieAfspraakID)
        REFERENCES Afspraken(AfspraakID),

    CHECK (AfspraakID <> ReferentieAfspraakID)
);
GO


-- =====================================
-- 9. TABEL OPERATIES
-- =====================================

CREATE TABLE Operaties (
    AfspraakID INT PRIMARY KEY,

    Beschrijving VARCHAR(500) NOT NULL,

    FOREIGN KEY (AfspraakID)
        REFERENCES Afspraken(AfspraakID)
);
GO
