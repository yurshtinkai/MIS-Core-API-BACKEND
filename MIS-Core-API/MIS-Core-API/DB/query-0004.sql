    USE MISCoreDB;
    GO

    INSERT INTO [dbo].DocumentStatus  
        VALUES ('Pending', 1),
               ('In Review', 1),
               ('Approved', 1),
               ('Actioned', 1),
               ('Rejected', 1);
    INSERT INTO [dbo].OfficeType  
        VALUES ('Local Office', 1),
               ('National Office', 1),
               ('Barangay', 1),
               ('External Office', 1),
               ('School', 1);
    INSERT INTO [dbo].[Role]  
        VALUES ('System Administrator', 'sysAdmin', 1),
               ('Document Controller', 'docController', 1),
               ('Division Head', 'divHead', 1),
               ('Department Head', 'deptHead', 1),
               ('Assistant Department Head', 'asstDeptHead', 1);
    INSERT INTO [dbo].Person 
        VALUES ('', 'Admin 1', 'System', '', 'Male', 40, '1985-02-20', '09661420407', 'jcomp.e85@gmail.com', 'generic-user.png', 1), --1
               ('', 'Admin 2', 'System', '', 'Female', 30, NULL, '', 'voncabilao@gmail.com', 'generic-user.png', 1), --2
               ('Ms.', 'Pogado', 'Hershe', 'Inao', 'Female', NULL, NULL, '', 'hershesollano@gmail.com', 'generic-user.png', 1), --3
               ('Engr.', 'Saga', 'Jelousy', 'Asebo', 'Male', 40, NULL, '', 'jelousy.saga@mymandaue.com', 'generic-user.png', 1), --4
               ('Atty.', 'Giduquio', 'Charmaie', 'Brigoli', 'Female', NULL, NULL, '', 'charmaie.brigoli@mymandaue.com', 'generic-user.png', 1), --5
               ('Atty.', 'Diano', 'Darryl', 'J.', 'Male', NULL, NULL, '', '', 'generic-user.png', 1), --6
               ('Engr.', 'Cosedo', 'Krister Corregidor', 'K.', 'Male', NULL, NULL, '', 'krister.cosedo@mymandaue.com', 'generic-user.png', 1); --7
    INSERT INTO [dbo].[User] 
        VALUES ('sysadmin1', 'ABku9WiGKklgTF28JidPlSSID6NkoiCcfTTI2JF0b8GLVgNXQ/QqHIjBUpUYEgtguw==', '2025-07-01 15:36:28.033', 1, NULL, NULL, NULL, 1),
               ('sysadmin2', 'ABku9WiGKklgTF28JidPlSSID6NkoiCcfTTI2JF0b8GLVgNXQ/QqHIjBUpUYEgtguw==', '2025-07-01 15:36:28.033', 1, NULL, NULL, NULL, 1);
    INSERT INTO [dbo].PersonUser 
        VALUES (1, 1),
               (2, 2);
    INSERT INTO [dbo].UserRole 
        VALUES (1, 1),
               (2, 1);
    --Local Offices
    INSERT INTO [dbo].Department 
        VALUES ('Bids and Awards Committee', 'BAC', 'Atty. Giovanni Y. Tianero', 1), --1
               ('Business Permit and Licensing Office', 'BPLO', 'Atty. August Lizer M. Malate', 1), --2
               ('City Accounting Office', '', 'Ms. Ma. Elena P. Yap', 1), --3
               ('City Administrator''s Office', '', 'Atty. Gonzalo D. Malig-on', 1), --4
               ('City Agriculturist Office', '', 'Ms. Pretty Sharon C. Mangadlao', 1), --5
               ('City Assessor''s Office', '', 'Atty. Giovanni Y. Tianero', 1), --6
               ('City Budget Office', 'CBO', 'Atty. Giovanni Y. Tianero', 1), --7
               ('City Cooperative Office', '', 'Atty. Nenita C. Layese', 1), --8
               ('City Disaster Risk Reduction Management Office', 'CDRRMO', 'Mr. Buddy Alain C. Ybañez', 1), --9
               ('City Engineer''s Office', 'CEO', 'Engr. Marivic P. Cabigas', 1), --10
               ('City Environment and Natural Resources Office', 'CENRO', 'Ar. Araceli G. Barlam', 1), --11
               ('City Health Office', 'CHO', 'Dr. Dominga G. Obenza', 1), --12
               ('City Legal Office', '', 'Atty. John Eddu V. Ibañez', 1), --13
               ('City Library Office', '', 'Ms. Angelina A. Cagatulia', 1), --14
               ('City Mayor''s Office', 'CMO', 'Hon. Thadeo Jovito M. Ouano', 1), --15
               ('City Nutrition Office', 'CNO', 'Dr. Dominga G. Obenza', 1), --16
               ('City Planning and Development Office', 'CPDO', 'Ar. Marlo D. Ocleasa', 1), --17
               ('City Social Welfare Services', 'CSWS', 'Mr. Camilo S. Basaca Jr.', 1), --18
               ('City Treasurer''s Office', 'CTO', '', 1), --19
               ('City Veterinary Office', 'CVO', 'Dr. Karen S. Merilles', 1), --20
               ('City Vice-Mayor''s Office', '', 'Hon. Glenn O. Bercede', 1), --21
               ('Department of General Services', 'DGS', 'Engr. Marivic P. Cabigas', 1), --22
               ('Housing and Urban Development Office', 'HUDO', 'Atty. Johnbee R. Biton', 1), --23
               ('Human Resource Management Office', 'HRMO', 'Mr. Damaso G. Tumulak', 1), --24
               ('Local Civil Registrar', 'LCR', 'Ms. Thelma C. Crisologo', 1), --25
               ('Mandaue City College', 'MCC', 'Dr. Joey U. Rivamonte', 1), --26
               ('Mandaue City College Technical and Entrepreneurial Skills Training Center', 'MCCTESTC', 'Ms. Melinda Bihag', 1), --27
               ('Mandaue City Hospital', 'MCH', 'Dr. Jake Ian P. Seno', 1), --28
               ('Mandaue City Public Market', 'MCPM', 'Ms. Jenny P. Ceniza', 1), --29
               ('Mandaue City Sports Office', 'MCSO', 'Ms. Mary Joy Tabal-Jimenez', 1), --30
               ('Substance Abuse and Mental Health Services Office', 'SAMHSO', 'Atty. Ebenezer Daryl P. Manzano', 1), --31
               ('Mandaue City Youth Development Office', 'MCYDO', 'Ms. Alyx Sandrah R. Manatad', 1), --32
               ('Mandaue Investment Promotions Tourism Action Center', 'MIPTAC', 'Mr. Kristian Marc H. Cabahug', 1), --33
               ('Management Information Systems Office', 'MISO', 'Engr. Krister Corregidor K. Cosedo', 1), --34
               ('Office of Strategy Management', 'OSM', 'Ms. Genee Lou T. Nuñez', 1), --35
               ('Office of the Building Official', 'OBO', 'Engr. Crystal C. Solomon', 1), -- 36
               ('Office of the Senior Citizens Affairs', 'OSCA', 'Mr. Diosdado P. Suico', 1), -- 37
               ('Persons with Disability Affairs Office', 'PDAO', 'Dr. Michael Allan O. Pielago', 1), --38
               ('Public Employment Services Office', 'PESO', 'Mr. Musoline V. Suliva', 1), --39
               ('Public Information Office', 'PIO', 'Ms. Karla Victoria B. Cortes', 1), --40
               ('Sangguniang Panlungsod', 'SP', 'Ms. Frelyn F. Mabanag', 1), --41
               ('Slaughter House', '', 'Engr. Andres C. Suson', 1), --42
               ('Traffic Enforcement Agency of Mandaue', 'TEAM', 'Mr. Edwin Anthony G. Jumao-as', 1); --43
    --National Offices
    INSERT INTO [dbo].NationalOffice 
        VALUES ('Branch 1', '', '', 1), --1
               ('Branch 2', '', '', 1), --2
               ('Branch 28', '', '', 1), --3
               ('Branch 3', '', '', 1), --4
               ('Branch 55', '', '', 1), --5
               ('Branch 56', '', '', 1), --6
               ('Branch 6', '', '', 1), --7
               ('Branch 83', '', '', 1), --8
               ('Branch 84', '', '', 1), --9
               ('Branch 85', '', '', 1), --10
               ('Branch 86', '', '', 1), --11
               ('Branch 87', '', '', 1), --12
               ('Branch 88', '', '', 1), --13
               ('Branch 89', '', '', 1), --14
               ('Bureau of Fire Protection', 'BFP', 'CInsp. Arnel Abella', 1), --15
               ('Clerk of Court (MTCC)', '', '', 1), --16
               ('Clerk of Court (RTC)', '', '', 1), --17
               ('Commission on Audit', 'COA', '', 1), --18
               ('Commission on Elections', 'COMELEC', 'Ms. Anna Fleur A. Gujilde', 1), --19
               ('Civil Service Commission', 'CSC', '', 1), --20
               ('Department of Education', 'DepEd', 'Dr. Bianito Dagatan, CESO V', 1), --21
               ('Department of Interior and Local Government', 'DILG', 'Dir. Johnjoan A. Mende', 1), --22
               ('Mandaue City Police Office', 'MCPO', 'PCol. Maribel Gepigan', 1), --23
               ('National Bureau of Investigation', 'NBI', '', 1), --24
               ('Philippine Drug Enforcement Agency', 'PDEA', '', 1), --25
               ('Post Office', '', '', 1), --26
               ('Probation Office', '', '', 1), --27
               ('Prosecutor''s Office', '', '', 1), --28
               ('Register of Deeds', '', '', 1), --29
               ('Regional Trial Court', 'RTC', '', 1); --30
    --Barangays
    INSERT INTO [dbo].Barangay 
        VALUES ('Alang-Alang', 'Hon. Jesse James L. Go', '(032)-520-8206', 1), --1
               ('Bakilid', 'Hon. Roy C. Lumapas', '(032)-238-8854', 1), --2
               ('Banilad', 'Hon. Greg B. Yap', '348-7799', 1), --3
               ('Basak', 'Hon. Felipe M. Diano', '328-1399', 1), --4
               ('Cabancalan', 'Hon. Francis Karlo C. Remedio', '384-4378', 1), --5
               ('Cambaro', 'Hon. Maricar S. Cañete', '520-1817', 1), --6
               ('Canduman', 'Hon. Dante A. Borbajo', '255-2972', 1), --7
               ('Casili', 'Hon. Robert S. Santillana', '(032)-236-1692', 1), --8
               ('Casuntingan', 'Hon. Jose Ronnie S. Ranile', '345-0985', 1), --9
               ('Centro', 'Hon. Ignacio G. Cortes', '261-3826', 1), --10
               ('Cubacub', 'Hon. Almario P. Bihag', '238-5492', 1), --11
               ('Guizo', 'Hon. Jesus C. Neri', '266-0456', 1), --12
               ('Ibabao-Estancia', 'Hon. Romulo P. Echavez', '345-0132', 1), --13
               ('Jagobiao', 'Hon. Marydith M. Merino', '268-3370', 1), --14
               ('Labogon', 'Hon. Helbert B. Nejana', '', 1), --15
               ('Looc', 'Hon. Raul F. Cabahug', '273-4488', 1), --16
               ('Maguikay', 'Hon. Eduardo B. Gumera', '236-2188', 1), -- 17
               ('Mantuyong', 'Hon. Julius Ceasar L. Areopagita', '0923-145-3700', 1), --18
               ('Opao', 'Hon. Nixon T. Dizon', '238-0771', 1), --19
               ('Pagsabungan', 'Hon. Asterio J. Suson', '888-7166', 1), --20
               ('Pakna-an', 'Hon. Marisa Fe T. Ulgasan', '', 1), --21
               ('Subangdaku', 'Hon. Rmonita R. Manatad', '0968-264-7888', 1), --22
               ('Tabok', 'Hon. Dario S. Tarriman', '343-9489', 1), --23
               ('Tawason', 'Hon. Glenn S. Bordario', '', 1), --24
               ('Tingub', 'Hon. Mario B. Bihag', '346-9007', 1), --25
               ('Tipolo', 'Hon. Restituto Villanueva', '345-4200', 1), --26
               ('Umapad', 'Hon. Reb V. Cortes', '(032)-232-3274', 1); --27
    --Schools
    INSERT INTO [dbo].School  
        VALUES ('Academy for Creating Enterprise', '', '', '', '', 1),
               ('AMA Computer Learning Center College of Mandaue', 'ACLC-Mandaue', '', '', '', 1),
               ('AMA Computer College', '', '', '', '', 1),
               ('Asian College of Technology - CyberTower Campus', 'ACT-CyberTower', '', '', '', 1),
               ('Asian College of Technology - Bulacao Campus', 'ACT-Bulacao', '', '', '', 1),
               ('Asian College of Technology - CyberTower 2 Campus', 'ACT-CyberTower 2', '', '', '', 1),
               ('Asian College of Technology - Talamban Campus', 'ACT-Talamban', '', '', '', 1),
               ('Baptist Theological College', '', '', '', '', 1),
               ('Benedicto College – Mandaue City Campus', '', '', '', '', 1),
               ('Benedicto College – Mandaue City Technical-Vocational and Senior High School Campus', '', '', '', '', 1),
               ('Benedicto College – Cebu City Campus', '', '', '', '', 1),
               ('Benthel Asia School of Technology', '', '', '', '', 1),
               ('CBD College', '', '', '', '', 1),
               ('Cebu Aeronautical Technical School', 'CATS', '', '', '', 1),
               ('Cebu Doctors'' University', 'CDU', '', '', '', 1),
               ('Cebu Eastern College', 'CEC', '', '', '', 1),
               ('Cebu Institute of Medicine', 'CIM', '', '', '', 1),
               ('Cebu Institute of Technology – University', 'CIT-U', '', '', '', 1),
               ('Cebu Mary Immaculate College', 'CMIC', '', '', '', 1),
               ('Cebu Normal University', 'CNU', '', '', '', 1),
               ('Cebu Roosevelt Memorial Colleges', 'CRMC', '', '', '', 1),
               ('Cebu Sacred Heart College - Main Campus', 'CSHC-Main', '', '', '', 1),
               ('Cebu Sacred Heart College - Carcar Campus', 'CSHC-Carcar', '', '', '', 1),
               ('Cebu School of Midwifery', 'CSM', '', '', '', 1),
               ('Cebu Technological University - Main Campus', 'CTU-Main', '', '', '', 1),
               ('Cebu Technological University – Danao Satellite Campus', 'CTU-Danao', '', '', '', 1),
               ('Cebu Technological University – City of Naga Extension Campus', 'CTU-Naga', '', '', '', 1),
               ('Cebu Technological University – San Fernando Extension Campus', 'CTU-San Fernando', '', '', '', 1),
               ('Central Philippine Bible College', 'CPBC', '', '', '', 1),
               ('Centre for International Education Global Colleges', '', '', '', '', 1),
               ('Colegio de la Inmaculada Concepcion – Cebu', 'CIC-Cebu', '', '', '', 1),
               ('Colegio de la Inmaculada Concepcion – Mandaue', 'CIC-Mandaue', '', '', '', 1),
               ('Colegio de San Antonio de Padua', '', '', '', '', 1),
               ('Colegio del Santo Niño de Cebu', '', '', '', '', 1),
               ('Colegio del Santo Niño – Augustinian', '', '', '', '', 1),
               ('College of Technological Sciences – Cebu', 'CTS-Cebu', '', '', '', 1),
               ('Collegium Societatis Angeli Pacis', '', '', '', '', 1),
               ('Concord Technical Institute', 'CTI', '', '', '', 1),
               ('Don Bosco Technical College – Cebu', '', '', '', '', 1),
               ('Evangelical Theological College of the Philippines', 'ETCP', '', '', '', 1),
               ('Golden Success College', 'GSC', '', '', '', 1),
               ('iAcademy – Cebu', '', '', '', '', 1),
               ('Immanuel Bible College', 'IBC', '', '', '', 1),
               ('Indiana Aerospace University', 'IAU', '', '', '', 1),
               ('Informatics College - Cebu', '', '', '', '', 1),
               ('Informatics College - Consolacion', '', '', '', '', 1),
               ('Intellisense Institute of Technology', 'IIT', '', '', '', 1),
               ('International Academy of Film and Television', 'IAFT', '', '', '', 1),
               ('La Consolacion College - Liloan', '', '', '', '', 1),
               ('Lapu-Lapu Cebu International College', 'LCIC', '', '', '', 1),
               ('Lapu-Lapu City College', 'LLCC', '', '', '', 1),
               ('Larmen de Guia Memorial College', 'LGMC', '', '', '', 1),
               ('Lyceum of Cebu', '', '', '', '', 1),
               ('Mandaue City Central School', 'MCCS', '', '', '', 1),
               ('Mandaue City College', 'MCC', '', '', '', 1),
               ('Mandaue City Comprehensive National High School', 'MCCNHS', '', '', '', 1),
               ('Mandaue City Science High School', 'MCSHS', '', '', '', 1),
               ('Mary''s Children Formation College', 'MCFC', '', '', '', 1),
               ('Matias H. Aznar Memorial College of Medicine', 'MHAM CM', '', '', '', 1),
               ('Microsystems International Institute of Technology', 'MIIT', '', '', '', 1),
               ('Northeastern Cebu Colleges', 'NCC', '', '', '', 1),
               ('Philippine State College of Aeronautics – Mactan Benito Ebuen Air Base', 'PhilSCA-Mactan', '', '', '', 1),
               ('Professional Academy of the Philippines', 'PAP', '', '', '', 1),
               ('Rizwoods Colleges', '', '', '', '', 1),
               ('Royal Christian College', 'RCC', '', '', '', 1),
               ('Saint Louis College - Cebu', '', '', '', '', 1),
               ('San Carlos Seminary College', '', '', '', '', 1),
               ('San Roque College de Cebu', '', '', '', '', 1),           
               ('Salazar Colleges of Science and Institute of Technology - Main Campus', 'SCSIT-Main', '', '', '', 1),
               ('Salazar Colleges of Science and Institute of Technology - Talisay Campus', 'SCSIT-Talisay', '', '', '', 1),
               ('St. Catherine''s College', 'SCC', '', '', '', 1),                     
               ('St. Cecilia''s College – Cebu', 'SCC-C', '', '', '', 1),
               ('Sto. Tomas College - Danao City', 'STC-D', '', '', '', 1),
               ('Southwestern University', 'SWU', '', '', '', 1),
               ('Tabor Hill College', 'THC', '', '', '', 1),
               ('Talisay City College', 'TCC', '', '', '', 1),
               ('Trade-Tech International Science Institute', 'TTISI', '', '', '', 1),
               ('University of Cebu - Main Campus', 'UC-Main', '', '', '', 1),
               ('University of Cebu - Banilad Campus', 'UC-Banilad', '', '', '', 1),  
               ('University of Cebu - Lapu-Lapu and Mandaue Campus', 'UCLM', '', '', '', 1),
               ('University of Cebu - Maritime Education and Training Center', 'UC-METC', '', '', '', 1),
               ('University of Cebu - Pardo-Talisay Campus', 'UC-PT', '', '', '', 1),
               ('University of San Carlos - Main Campus', 'USC-Main', '', '', '', 1),
               ('University of San Carlos - Talamban Campus', 'USC-TC', '', '', '', 1),
               ('University of San Jose-Recoletos - Main Campus', 'USJ-R Main', '', '', '', 1),
               ('University of San Jose-Recoletos - Basak Campus', 'USJ-R Basak', '', '', '', 1),
               ('University of Southern Philippines Foundation', 'USPF', '', '', '', 1),
               ('University of the Philippines - Cebu', 'UP-Cebu', '', '', '', 1),
               ('University of the Visayas - Main Campus', 'UV-Main', '', '', '', 1),
               ('University of the Visayas - Danao Campus', 'UV-Danao', '', '', '', 1),
               ('University of the Visayas - Gullas College of Medicine', 'UV-Gullas', '', '', '', 1),
               ('University of the Visayas - Minglanilla Campus', 'UV-Minglanilla', '', '', '', 1),
               ('Velez College', '', '', '', '', 1),
               ('Visayan Nazarene Bible College', 'VNBC', '', '', '', 1);
    INSERT INTO [dbo].LocalContactNo 
        VALUES (1, 1, '1048'),
               (2, 1, '1024'),
               (2, 1, '1026'),
               (3, 1, '1123'),
               (3, 1, '1124'),
               (4, 1, '1012'),
               (4, 1, '1047'),
               (6, 1, '1056'),
               (6, 1, '1057'),
               (9, 1, '1000'),
               (9, 1, '1102'),
               (11, 1, '1079'),
               (12, 1, '1049'),
               (12, 1, '1121'),
               (12, 1, '1118'),
               (12, 1, '1025'),
               (12, 1, '1031'),
               (12, 1, '1120'),
               (13, 1, '1045'),
               (14, 1, '1085'),
               (15, 1, '1003'),
               (15, 1, '1106'),
               (15, 1, '1054'),
               (15, 1, '1028'),
               (15, 1, '1127'),
               (17, 1, '1058'),
               (17, 1, '1059'),
               (18, 1, '1041'),
               (18, 1, '1088'),
               (18, 1, '1078'),
               (19, 1, '1068'),
               (19, 1, '1081'),
               (19, 1, '1066'),
               (20, 1, '1093'),
               (20, 1, '1030'),
               (21, 1, '1087'),
               (21, 1, '1074'),
               (21, 1, '1075'),
               (22, 1, '1089'),
               (23, 1, '1067'),
               (24, 1, '1039'),
               (24, 1, '1029'),
               (25, 1, '1092'),
               (30, 1, '1077'),
               (30, 1, '1080'),
               (31, 1, '1126'),
               (33, 1, '1110'),
               (34, 1, '1038'),
               (35, 1, '1060'),
               (39, 1, '1094'),
               (40, 1, '1082'),
               (40, 1, '1083'),
               (41, 1, '1087'),
               (41, 1, '1074'),
               (41, 1, '1072'),
               (41, 1, '1075'),
               (41, 1, '1019'),
               (42, 1, '1007'),
               (43, 1, '1035'),
               (43, 1, '1101'),
               (18, 2, '1090'),
               (19, 2, '1095'),
               (22, 2, '1063');
    INSERT INTO [dbo].OfficeContactNo 
        VALUES (3, 1, '345-3962'),
               (3, 1, '346-0591'),
               (4, 1, '383-1652'),
               (5, 1, '345-2090'),
               (7, 1, '345-3671'),
               (7, 1, '346-2491'),
               (8, 1, '420-2993'),
               (9, 1, '239-7386'),
               (10, 1, '344-0608'),
               (10, 1, '344-0600'),
               (11, 1, '346-4800'),
               (12, 1, '238-6729'),
               (14, 1, '346-5832'),
               (15, 1, '344-3322'),
               (16, 1, '344-0350'),
               (17, 1, '422-8205'),
               (18, 1, '343-9441'),
               (19, 1, '346-9034'),
               (20, 1, '272-8835'),
               (21, 1, '384-0595'),
               (22, 1, '344-0463'),
               (22, 1, '344-0464'),
               (22, 1, '344-3222'),
               (24, 1, '272-7402'),
               (25, 1, '344-0096'),
               (26, 1, '239-5989'),
               (27, 1, '268-0566'),
               (28, 1, '345-9739'),
               (28, 1, '345-9741'),
               (28, 1, '345-9742'),
               (29, 1, '344-3640'),
               (32, 1, '232-0012'),
               (33, 1, '888-7895'),
               (36, 1, '344-0608'),
               (36, 1, '344-0600'),
               (37, 1, '346-9790'),
               (39, 1, '345-4952'),
               (41, 1, '384-0595'),
               (43, 1, '345-4176'),
               (15, 2, '344-4747'),
               (19, 2, '236-3676'),
               (21, 2, '345-0545'),
               (21, 2, '520-9954'),
               (22, 2, '236-2948'),
               (23, 2, '238-7764'),
               (23, 2, '420-4301'),
               (23, 2, '420-2279');
    INSERT INTO [dbo].OfficeEmailAdd 
        VALUES (1, 1, 'bac@mandauecity.gov.ph'),
               (2, 1, 'bplo@mandauecity.gov.ph'),
               (3, 1, 'accounting@mandauecity.gov.ph'),
               (4, 1, 'administrator@mandauecity.gov.ph'),
               (5, 1, 'agriculture@mandauecity.gov.ph'),
               (6, 1, 'assessors@mandauecity.gov.ph'),
               (7, 1, 'cbo@mandauecity.gov.ph'),
               (8, 1, 'coop@mandauecity.gov.ph'),
               (9, 1, 'cdrrmo@mandauecity.gov.ph'),
               (10, 1, 'engineering@mandauecity.gov.ph'),
               (11, 1, 'cenro@mandauecity.gov.ph'),
               (12, 1, 'health@mandauecity.gov.ph'),
               (13, 1, 'legal@mandauecity.gov.ph'),
               (14, 1, 'library@mandauecity.gov.ph'),
               (15, 1, 'cmo@mandauecity.gov.ph'),
               (16, 1, 'cno.mandaue@gmail.com'),
               (17, 1, 'cpdo@mandauecity.gov.ph'),
               (18, 1, 'welfare@mandauecity.gov.ph'),
               (19, 1, 'cto@mandauecity.gov.ph'),
               (20, 1, 'veterinary@mandauecity.gov.ph'),
               (21, 1, 'sp@mandauecity.gov.ph'),
               (22, 1, 'dgs@mandauecity.gov.ph'),
               (23, 1, 'hudo@mandauecity.gov.ph'),
               (24, 1, 'hrmo@mandauecity.gov.ph'),
               (25, 1, 'lcr@mandauecity.gov.ph'),
               (26, 1, 'mcc@mandauecitycollege.com'),
               (28, 1, 'mch@mandauecity.gov.ph'),
               (29, 1, 'market@mandauecity.gov.ph'),
               (30, 1, 'sports@mandauecity.gov.ph'),
               (31, 1, 'sapo@mandauecity.gov.ph'),
               (32, 1, 'lydo@mandauecity.gov.ph'),
               (33, 1, 'mipac@mandauecity.gov.ph'),
               (33, 1, 'tourism@mandauecity.gov.ph'),
               (34, 1, 'miso@mandauecity.gov.ph'),
               (35, 1, 'osm@mandauecity.gov.ph'),
               (36, 1, 'obo@mandauecity.gov.ph'),
               (39, 1, 'peso@mandauecity.gov.ph'),
               (40, 1, 'pio@mandauecity.gov.ph'),
               (41, 1, 'sp@mandauecity.gov.ph'),
               (43, 1, 'team@mandauecity.gov.ph');
    INSERT INTO [dbo].Division  
        VALUES ('IT Infrastructure Operations Division', 'Ms. Hershe I. Pogado', 34, 1),
               ('Systems Development and Maintenance Division','Engr. Jelousy A. Saga', 34, 1),
               ('Project Management Division', 'Atty. Charmaie B. Giduquio', 34, 1),
               ('Administrative Division', 'Mr. Francis Simeon J. del Rosario', 34, 1);
    INSERT INTO [dbo].DocumentType  
        VALUES ('Request for Tech Assistance', 'Incoming', 1), --1
               ('LED Wall Request', 'Incoming', 1), --2
               ('Telephone Line Assistance', 'Incoming', 1), --3
               ('DMU Research', 'Incoming', 1), --4
               ('Project Update', 'Incoming', 1), --5
               ('Status Report', 'Incoming', 1), --6
               ('Invitation', 'Incoming', 1), --7
               ('Memo', 'Incoming', 1), --8
               ('Notice of Meeting', 'Incoming', 1), --9
               ('Benchmarking Letter', 'Incoming', 1), --10
               ('Ordinance', 'Incoming', 1), --11
               ('Orders', 'Incoming', 1), --12
               ('Others (General)', 'Incoming', 1), --13
               ('Notice of Meeting', 'Outgoing', 1), --14
               ('Request Letter', 'Outgoing', 1), --15
               ('Invitation', 'Outgoing', 1), --16
               ('Purchase Request', 'Outgoing', 1), --17
               ('Obligation Request', 'Outgoing', 1), --18
               ('Others (General)', 'Outgoing', 1); --19
    INSERT INTO [dbo].PersonDepartment 
        VALUES (3, 34),
               (4, 34),
               (5, 34),
               (6, 34);
    INSERT INTO [dbo].DocumentMapping 
        VALUES (1, 1, 3),
               (2, 1, 3),
               (3, 1, 3),
               (4, 2, 4),
               (5, 3, 5),
               (6, 3, 5),
               (7, 4, 6),
               (8, 4, 6),
               (9, 4, 6),
               (10, 4, 6),
               (11, 4, 6),
               (12, 4, 6),
               (13, NULL, NULL),
               (14, NULL, NULL),
               (15, NULL, NULL),
               (16, NULL, NULL),
               (17, NULL, NULL),
               (18, NULL, NULL),
               (19, NULL, NULL);
    GO