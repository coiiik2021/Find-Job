

CREATE TABLE JobPositions (
    PositionID INT PRIMARY KEY IDENTITY,
    username VARCHAR(50),
    PositionName VARCHAR(255),
    Salary VARCHAR(255),
    FOREIGN KEY (username) REFERENCES Company(username)
);

INSERT INTO JobPositions (username, PositionName, Salary)
VALUES 
('Staff', 'comp1', 'Position A', '5'),
('Staff', 'comp2', 'Position B', '6'),
('Manager', 'comp3', 'Position C', '7'),
('Secretary', 'comp4', 'Position D', '8');


CREATE TABLE JobDescriptions(
    job_description1 VARCHAR(50),
    job_description2 VARCHAR(50),
    job_description3 VARCHAR(50),
    PositionID INT,
    FOREIGN KEY (PositionID) REFERENCES JobPositions(PositionID)
)

-- select * from JobDescriptions
INSERT INTO JobDescriptions (job_description1, job_description2, job_description3,  PositionID)
VALUES('DES1', 'DES2', 'DES3', 1)

CREATE TABLE JobRequirements(
    req1 VARCHAR(50),
    req2 VARCHAR(50),
    req3 VARCHAR(50),
    PositionID INT,
    FOREIGN KEY (PositionID) REFERENCES JobPositions(PositionID)
)


INSERT INTO JobRequirements(req1, req2, req3,  PositionID)
VALUES('requirements1', 'requirements2', 'requirements3', 4)

CREATE TABLE JobInfor(
    DateSub DATE,
	GenderReq bit,
	DegreeReq varchar(50),
	Career varchar(50),
	rank varchar(50),
	numberOfRecruits int,
	experienceReq varchar(50),
	fromOfWork varchar(50),
    PositionID INT,
    FOREIGN KEY (PositionID) REFERENCES JobPositions(PositionID)
)

-- Chèn dữ liệu cho bảng JobInfor
INSERT INTO JobInfor (DateSub, GenderReq, DegreeReq, Career, rank, numberOfRecruits, experienceReq, fromOfWork, PositionID)
VALUES 
('2024-03-14', 1, 'Bachelor', 'Software Engineer', 'Senior', 5, '3 years', 'Full-time', 1),
('2024-03-15', 0, 'Bachelor', 'Data Analyst', 'Junior', 3, '1 year', 'Part-time', 2),
('2024-03-16', 1, 'Master', 'Project Manager', 'Senior', 2, '5 years', 'Full-time', 3),
('2024-03-16', 1, 'Master', 'Project Manager', 'Senior', 2, '5 years', 'Full-time', 4)


CREATE TABLE UNGVIEN (
    username VARCHAR(50) PRIMARY KEY,
    email VARCHAR(100) NOT NULL,
    sdt VARCHAR(15) NOT NULL,
    passwd VARCHAR(100) NOT NULL
);


INSERT INTO UNGVIEN (username, email, sdt, passwd) VALUES
('user1', 'user1@example.com', '1234567890', 'password1'),
('user2', 'user2@example.com', '0987654321', 'password2'),
('user3', 'user3@example.com', '1112223333', 'password3'),
('user4', 'user4@example.com', '4445556666', 'password4'),
('user5', 'user5@example.com', '7778889999', 'password5'),
('user6', 'user6@example.com', '5554443333', 'password6'),
('user7', 'user7@example.com', '2223334444', 'password7'),
('user8', 'user8@example.com', '6667778888', 'password8'),
('user9', 'user9@example.com', '9998887777', 'password9'),
('user10', 'user10@example.com', '3332221111', 'password10');


CREATE TABLE company (
    username VARCHAR(50) PRIMARY KEY,
    email VARCHAR(100) NOT NULL,
    sdt VARCHAR(15) NOT NULL,
    passwd VARCHAR(100) NOT NULL,
	nameCompany varchar(100) not null,
	address VARCHAR(100) NOT NULL
);

INSERT INTO company (username, email, sdt, passwd, nameCompany, address) VALUES
('comp1', 'comp1@example.com', '1234567890', 'password1', 'Company 1', '123 Street, City'),
('comp2', 'comp2@example.com', '0987654321', 'password2', 'Company 2', '456 Avenue, Town'),
('comp3', 'comp3@example.com', '1112223333', 'password3', 'Company 3', '789 Road, Village'),
('comp4', 'comp4@example.com', '4445556666', 'password4', 'Company 4', '321 Lane, District'),
('comp5', 'comp5@example.com', '7778889999', 'password5', 'Company 5', '654 Boulevard, County'),
('comp6', 'comp6@example.com', '5554443333', 'password6', 'Company 6', '987 Circle, State'),
('comp7', 'comp7@example.com', '2223334444', 'password7', 'Company 7', '741 Square, Province'),
('comp8', 'comp8@example.com', '6667778888', 'password8', 'Company 8', '852 Park, Territory'),
('comp9', 'comp9@example.com', '9998887777', 'password9', 'Company 9', '369 Garden, Region'),
('comp10', 'comp10@example.com', '3332221111', 'password10', 'Company 10', '258 Plaza, Country');


CREATE TABLE Apply (
    applyID INT PRIMARY KEY IDENTITY,
    PositionID INT,
    username VARCHAR(50),
    
    FOREIGN KEY (PositionID) REFERENCES JobPositions(PositionID),
    FOREIGN KEY (username) REFERENCES UngVien(username)
);

create table informationUV(
	username varchar(50),
	fullName varchar(50),
	address varchar(255),
	certificate varchar(255),
	majorHistory varchar(255),
	education varchar(255),
	experience varchar(255),
	FOREIGN KEY (username) REFERENCES UNGVIEN(username)
);

insert into informationUV(username, fullName, address, certificate, majorHistory, education, experience)
values('cc100', 'Vuong', 'thu duc', 'toeic', 'gai', 'UTE', 'gai');

CREATE VIEW HistoryApply AS 
select a.username as userNameUV, j.PositionID, c.nameCompany, j.PositionName, j.Salary
from Apply as a join JobPositions as j on a.PositionID = j.PositionID join company as c on j.username = c.username





 CREATE TABLE CandidateCV (
    ID INT IDENTITY PRIMARY KEY,
	username VARCHAR(50),
    FullName VARCHAR(100),
    DateOfBirth DATE,
    Gender bit,
    Email VARCHAR(100),
    Phone VARCHAR(20),
    Address VARCHAR(255),
    Position VARCHAR(100),
    Salary varchar(50),
    Education VARCHAR(100),
    Major VARCHAR(100),
    GraduationYear date,
    WorkExperience VARCHAR(255),
    Skills VARCHAR(255),
    Certifications VARCHAR(255),
	FOREIGN KEY (username) REFERENCES UNGVIEN(username)
);

