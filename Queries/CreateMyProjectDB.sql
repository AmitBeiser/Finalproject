CREATE TABLE Users (
                       UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                       Role TEXT NOT NULL DEFAULT 'User',
                       FullName TEXT NOT NULL,
                       UserName TEXT NOT NULL UNIQUE,
                       Email TEXT NOT NULL UNIQUE,
                       Password TEXT NOT NULL,
                       ProfileImagePath TEXT,
                       IsBlocked INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE Vehicles (
                          VehicleId INTEGER PRIMARY KEY AUTOINCREMENT,
                          LicensePlate TEXT NOT NULL UNIQUE,
                          ModelName TEXT NOT NULL,
                          VehicleImagePath TEXT
);

CREATE TABLE UserVehicles (
                              Id INTEGER PRIMARY KEY AUTOINCREMENT,
                              UserId INTEGER NOT NULL,
                              VehicleId INTEGER NOT NULL,
                              UNIQUE (UserId, VehicleId),
                              FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
                              FOREIGN KEY (VehicleId) REFERENCES Vehicles(VehicleId) ON DELETE CASCADE
);

CREATE TABLE Posts (
                       PostId INTEGER PRIMARY KEY AUTOINCREMENT,
                       Caption TEXT NOT NULL,
                       ImagePath TEXT,
                       LicensePlate TEXT NOT NULL,
                       CreatedAt INTEGER NOT NULL, -- sqlite-net שומר תאריך כמספר (Ticks)
                       UserId INTEGER NOT NULL,
                       VehicleId INTEGER,
                       FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
                       FOREIGN KEY (VehicleId) REFERENCES Vehicles(VehicleId) ON DELETE SET NULL
);