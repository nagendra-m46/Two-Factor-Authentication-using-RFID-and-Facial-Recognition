# Two-Factor-Authentication-using-RFID-and-Facial-Recognition

# Intelligent IoT-Based Two-Factor Authentication System Using RFID and Facial Recognition

A secure access-control project that combines **RFID-based identification** with **facial recognition** to strengthen authentication for restricted areas such as strong rooms.

## 📌 Project Overview

Traditional access-control systems often rely on a single authentication method, such as a key, password, or RFID card. If a credential is lost, stolen, or misused, unauthorized access may become possible.

This project aims to develop a two-factor authentication system that combines RFID credentials with facial verification. The system is being developed incrementally, beginning with an RFID-based prototype and a desktop application, with additional biometric and IoT capabilities planned for later stages.

### Objectives

- Authenticate users using registered RFID cards.
- Integrate facial recognition as a second authentication factor.
- Simulate controlled door access and provide clear access-status feedback.
- Record authentication events in a database.
- Support unauthorized-access alerts and administrator verification in future development stages.
- Establish a foundation for future IoT and mobile application integration.

## 🏗️ System Architecture

The intended authentication workflow is:

```text
        Registered User
               |
               v
        RFID Card Scan
               |
               v
        Arduino UNO + RC522
               |
               v
       RFID Credential Check
               |
          Valid RFID?
          /         \
        No           Yes
        |              |
        v              v
   Access Denied   Facial Verification
                       |
                  Face Matches?
                   /        \
                 No          Yes
                 |            |
                 v            v
             Access       Authorize Access
              Denied           |
                               v
                      Door Status Simulation
                               |
                               v
                      Authentication Log
```

**Architecture note:** The diagram represents the intended end-to-end workflow. Hardware-to-desktop communication, automated facial verification, and the complete integrated workflow must be implemented and tested before they can be considered operational.

### Main Components

| Component | Responsibility |
|---|---|
| RFID reader | Reads the card identifier |
| Arduino UNO | Interfaces with the RFID reader |
| Desktop application | Provides the authentication interface and application logic |
| Facial recognition module | Planned biometric verification component |
| MySQL database | Stores authentication-related records, subject to the configured schema |
| Door simulation | Demonstrates the access-authorized or access-denied state |
| Administrator interface | Planned approval and monitoring functionality |

## 🔧 Hardware Requirements

### Initial RFID Prototype

- Arduino UNO
- MFRC522 RFID reader
- Compatible RFID card or key fob
- Jumper wires
- USB cable for Arduino programming and serial communication
- Computer running Windows for the desktop application

### Planned Extensions

- Camera for facial image capture and verification
- Door-status sensor or electronic locking hardware, depending on the final implementation
- Optional Wi-Fi-enabled microcontroller for IoT connectivity
- Optional mobile application for administrator approval and notifications

The additional components are part of the planned system and are not necessarily included in the current prototype.

## 💻 Software Requirements

- **Operating system:** Windows for building and running the existing desktop application
- **IDE:** Visual Studio with support for Windows Forms and .NET Framework projects
- **Framework:** .NET Framework 4.0, as specified in the current project configuration
- **Language:** C#
- **Database:** MySQL, when database functionality is configured
- **Microcontroller IDE:** Arduino IDE for the planned UNO firmware
- **RFID library:** MFRC522 library for Arduino
- **Version control:** Git and GitHub

The existing application uses Windows Forms and legacy DLL dependencies. Compatibility with a modern development environment should be verified before deployment.

## 📁 Repository Structure

```text
Two-Factor-Authentication-using-RFID-and-Facial-Recognition/
│
├── .gitignore
├── README.md
├── IOTModel.sln
│
└── IOTModel/
    ├── IOTModel.csproj
    ├── Program.cs
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    ├── Door.cs
    ├── Door.Designer.cs
    ├── Door.resx
    ├── Db.cs
    ├── Mac.cs
    ├── images/
    │   └── strongroom.jpg
    ├── lib/
    │   ├── Camera_NET.dll
    │   ├── DirectShowLib-2010.dll
    │   └── MySql.Data.dll
    └── Properties/
        ├── AssemblyInfo.cs
        ├── Resources.Designer.cs
        ├── Resources.resx
        ├── Settings.Designer.cs
        └── Settings.settings
```

The Arduino sketch and a fully integrated facial recognition module will be added when those components are developed.

## 🚀 Setup and Installation

### 1. Clone the Repository

Open a terminal on the development computer and run:

```bash
git clone https://github.com/nagendra-m46/Two-Factor-Authentication-using-RFID-and-Facial-Recognition.git
cd Two-Factor-Authentication-using-RFID-and-Facial-Recognition
```

### 2. Open the Visual Studio Solution

1. Open `IOTModel.sln` in Visual Studio on Windows.
2. Allow Visual Studio to load the project.
3. Verify that the project references resolve to the DLL files inside `IOTModel/lib/`.
4. Build the solution and review any compatibility or dependency errors.

The existing application targets .NET Framework 4.0. A compatible Windows development environment may be necessary.

### 3. Configure the Database

The updated database helper reads connection details from environment variables rather than embedding credentials in source code.

Configure these variables on the computer running the application:

| Environment variable | Value |
|---|---|
| `IOTMODEL_DB_SERVER` | MySQL server hostname |
| `IOTMODEL_DB_NAME` | Database name |
| `IOTMODEL_DB_USER` | Database username |
| `IOTMODEL_DB_PASSWORD` | Database password |

Use the values supplied by the database administrator. The database server, schema, tables, permissions, and connectivity must be configured separately.

**Security:** Never commit database passwords, tokens, or production connection strings to GitHub. If a password was previously exposed, rotate it with the database administrator.

### 4. Build and Run

1. Connect the project dependencies and configure the required database settings.
2. Select the appropriate build configuration in Visual Studio.
3. Build the solution.
4. Run the application and verify its existing desktop functionality.

The complete hardware and biometric workflow should be tested separately as those modules are integrated.

## 🔐 Security Considerations

- RFID identifiers should not be treated as secrets or as sufficient protection on their own.
- Facial recognition should include appropriate handling of false matches and false rejections.
- Consider liveness detection to reduce presentation attacks using photographs or videos.
- Use parameterized database queries and restrict database permissions.
- Protect captured facial images and authentication logs with appropriate access controls.
- Avoid storing unnecessary biometric data and obtain appropriate consent.
- Record failed authentication attempts and consider rate limiting and administrator alerts.
- Do not rely on a software door simulation as proof of physical lock security.

## 🛣️ Development Roadmap

- [x] Create the initial desktop application project.
- [x] Prepare a GitHub repository and portable project dependency paths.
- [ ] Develop the Arduino UNO and MFRC522 firmware.
- [ ] Establish and test serial communication between the Arduino and desktop application.
- [ ] Integrate RFID validation into the application.
- [ ] Implement and test facial recognition as the second factor.
- [ ] Connect successful authentication to the door simulation.
- [ ] Verify database logging and failure handling.
- [ ] Add administrator notifications and approval workflows.
- [ ] Evaluate optional IoT and mobile application integration.
- [ ] Test the complete workflow and document its results.

## 🧪 Testing Plan

The system should be evaluated using scenarios such as:

- Registered RFID card presented.
- Unknown or unregistered RFID card presented.
- Correct RFID card with a matching face.
- Correct RFID card with a non-matching face.
- Camera unavailable or facial verification unsuccessful.
- Database connection unavailable.
- Repeated failed authentication attempts.
- Communication failure between the Arduino and desktop application.

Expected outcomes should be documented after each scenario is implemented and tested.

## 🎓 Project Information

**Project category:** MCA academic project  
**Domain:** IoT, access control, computer vision, and application security  
**Repository:** [GitHub](https://github.com/nagendra-m46/Two-Factor-Authentication-using-RFID-and-Facial-Recognition)

## 📄 License

A license has not yet been selected. Add an appropriate license file before distributing the project for reuse.
