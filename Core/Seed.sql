SET NOCOUNT ON;

-------------------------------------------------------------------------------
-- 1. Seed Employee (35 Staff Members - Hardcoded)
-------------------------------------------------------------------------------
INSERT INTO [dbo].[Employee] (
    [EmployeeID], [EmployeeRole], [EmployeeDepartment], [EmployeeIC], [EmployeeDOB],
    [EmployeeLName], [EmployeeFName], [EmployeeStartDate], [EmployeeKPI],
    [EmployeeAddress], [EmployeeStatus], [EmployeePhone], [EmployeeEmail]
)
VALUES
    ('EMP0001', 'Workshop Manager', 'Workshop',   '850312-11-5001', '1985-03-12', 'Rahman',   'Ahmad',    '2021-01-15', '97% workshop SLA compliance',   '12 Jalan Sultan, Kuala Terengganu',      'full-time', '012-3456001', 'ahmad.rahman@workshop.my'),
    ('EMP0002', 'Workshop Manager', 'Workshop',   '870724-11-5002', '1987-07-24', 'Ismail',   'Rosli',    '2021-06-01', '95% on-time job completion',    '45 Taman Sri Intan, Kuala Terengganu',   'full-time', '013-9876002', 'rosli.ismail@workshop.my'),
    ('EMP0003', 'Workshop Manager', 'Workshop',   '891105-11-5003', '1989-11-05', 'Tan',      'Chong Wei','2022-02-10', '96% customer satisfaction',     '8 Jalan Batas Baru, Kuala Terengganu',   'full-time', '016-5566003', 'chongwei.tan@workshop.my'),
    ('EMP0004', 'Senior Mechanic',  'Workshop',   '900514-11-5004', '1990-05-14', 'Hussin',   'Farhan',   '2022-05-20', '96% on-time job completion',    '21 Jalan Air Jernih, Kuala Terengganu',  'full-time', '017-8899004', 'farhan.hussin@workshop.my'),
    ('EMP0005', 'Senior Mechanic',  'Workshop',   '910819-11-5005', '1991-08-19', 'Yusof',    'Hakim',    '2022-08-01', '94% first-time fix rate',       '33 Kampung Losong, Kuala Terengganu',    'full-time', '019-2233005', 'hakim.yusof@workshop.my'),
    ('EMP0006', 'Senior Mechanic',  'Workshop',   '920203-11-5006', '1992-02-03', 'Nair',     'Suresh',   '2022-09-15', '95% on-time job completion',    '14 Jalan Kamaruddin, Kuala Terengganu',  'full-time', '012-4455006', 'suresh.nair@workshop.my'),
    ('EMP0007', 'Senior Mechanic',  'Workshop',   '921028-11-5007', '1992-10-28', 'Lim',      'Daniel',   '2023-01-10', '93% first-time fix rate',       '56 Taman Permint, Kuala Terengganu',     'full-time', '014-6677007', 'daniel.lim@workshop.my'),
    ('EMP0008', 'Senior Mechanic',  'Workshop',   '930417-11-5008', '1993-04-17', 'Razak',    'Hafiz',    '2023-03-01', '94% on-time job completion',    '7 Jalan Tok Lam, Kuala Terengganu',      'full-time', '013-1122008', 'hafiz.razak@workshop.my'),
    ('EMP0009', 'Senior Mechanic',  'Workshop',   '930909-11-5009', '1993-09-09', 'Abdullah', 'Khairul',  '2023-04-12', '95% on-time job completion',    '92 Jalan Gong Badak, Kuala Nerus',       'full-time', '018-3344009', 'khairul.abdullah@workshop.my'),
    ('EMP0010', 'Senior Mechanic',  'Workshop',   '940122-11-5010', '1994-01-22', 'Omar',     'Azman',    '2023-06-05', '92% on-time job completion',    '19 Kampung Ladang, Kuala Terengganu',    'full-time', '017-5566010', 'azman.omar@workshop.my'),
    ('EMP0011', 'Mechanic',         'Workshop',   '940615-11-5011', '1994-06-15', 'Hassan',   'Firdaus',  '2023-07-01', '91% on-time job completion',    '30 Jalan Panji Alam, Kuala Terengganu',  'full-time', '012-7788011', 'firdaus.hassan@workshop.my'),
    ('EMP0012', 'Mechanic',         'Workshop',   '950211-11-5012', '1995-02-11', 'Zainal',   'Syafiq',   '2023-08-14', '90% on-time job completion',    '11 Taman Bukit Besar, Kuala Terengganu', 'full-time', '019-9900012', 'syafiq.zainal@workshop.my'),
    ('EMP0013', 'Mechanic',         'Workshop',   '950830-11-5013', '1995-08-30', 'Karim',    'Amir',     '2023-09-20', '89% on-time job completion',    '44 Jalan Sultan Sulaiman, KT',           'full-time', '013-2233013', 'amir.karim@workshop.my'),
    ('EMP0014', 'Mechanic',         'Workshop',   '960304-11-5014', '1996-03-04', 'Ibrahim',  'Nazri',    '2023-10-02', '92% on-time job completion',    '5 Kampung Bukit, Kuala Terengganu',      'full-time', '016-4455014', 'nazri.ibrahim@workshop.my'),
    ('EMP0015', 'Mechanic',         'Workshop',   '961118-11-5015', '1996-11-18', 'Chong',    'Kevin',    '2023-11-11', '90% on-time job completion',    '27 Jalan Air Jernih, Kuala Terengganu',  'full-time', '017-6677015', 'kevin.chong@workshop.my'),
    ('EMP0016', 'Mechanic',         'Workshop',   '970507-11-5016', '1997-05-07', 'Subra',    'Arjun',    '2024-01-08', '91% on-time job completion',    '63 Taman Chendering, Kuala Terengganu',  'full-time', '014-8899016', 'arjun.subra@workshop.my'),
    ('EMP0017', 'Mechanic',         'Workshop',   '970921-11-5017', '1997-09-21', 'Salleh',   'Irfan',    '2024-02-19', '88% on-time job completion',    '18 Jalan Hiliran, Kuala Terengganu',     'full-time', '012-1122017', 'irfan.salleh@workshop.my'),
    ('EMP0018', 'Mechanic',         'Workshop',   '980113-11-5018', '1998-01-13', 'Mansor',   'Zul',      '2024-03-25', '90% on-time job completion',    '81 Kampung Manir, Kuala Terengganu',     'full-time', '018-3344018', 'zul.mansor@workshop.my'),
    ('EMP0019', 'Mechanic',         'Workshop',   '980726-11-5019', '1998-07-26', 'Daud',     'Aiman',    '2024-05-01', '89% on-time job completion',    '3 Jalan Mengabang Telipot, Kuala Nerus', 'full-time', '013-5566019', 'aiman.daud@workshop.my'),
    ('EMP0020', 'Mechanic',         'Workshop',   '990402-11-5020', '1999-04-02', 'Nordin',   'Faiz',     '2024-06-15', '91% on-time job completion',    '22 Taman Wakaf Tembesu, Kuala Nerus',    'full-time', '019-7788020', 'faiz.nordin@workshop.my'),
    ('EMP0021', 'Mechanic',         'Workshop',   '991010-11-5021', '1999-10-10', 'Latif',    'Danish',   '2024-07-08', '87% on-time job completion',    '16 Jalan Batu Buruk, Kuala Terengganu',  'full-time', '016-9900021', 'danish.latif@workshop.my'),
    ('EMP0022', 'Mechanic',         'Workshop',   '000228-11-5022', '2000-02-28', 'Bakar',    'Haikal',   '2024-08-19', '88% on-time job completion',    '9 Kampung Tanjung, Kuala Terengganu',    'full-time', '017-2233022', 'haikal.bakar@workshop.my'),
    ('EMP0023', 'Service Advisor',  'Front Desk', '961103-11-5023', '1996-11-03', 'Zainal',   'Nurul',    '2023-02-01', '4.9/5 customer rating',         '8 Jalan Batas Baru, Kuala Terengganu',   'full-time', '019-2233023', 'nurul.zainal@workshop.my'),
    ('EMP0024', 'Service Advisor',  'Front Desk', '970415-11-5024', '1997-04-15', 'Yusof',    'Aisyah',   '2023-05-10', '4.8/5 customer rating',         '15 Taman Sri Kolam, Kuala Terengganu',   'full-time', '012-4455024', 'aisyah.yusof@workshop.my'),
    ('EMP0025', 'Service Advisor',  'Front Desk', '980808-11-5025', '1998-08-08', 'Abdullah', 'Siti',     '2024-01-15', '4.7/5 customer rating',         '29 Jalan Sultan Mahmud, KT',             'full-time', '013-6677025', 'siti.abdullah@workshop.my'),
    ('EMP0026', 'Service Advisor',  'Front Desk', '990125-11-5026', '1999-01-25', 'Wong',     'Mei Ling', '2024-04-01', '4.8/5 customer rating',         '40 Jalan Tok Lam, Kuala Terengganu',     'full-time', '016-8899026', 'meiling.wong@workshop.my'),
    ('EMP0027', 'Service Advisor',  'Front Desk', '000612-11-5027', '2000-06-12', 'Halim',    'Nadia',    '2025-01-10', '4.6/5 customer rating',         '11 Kampung Atas Tol, Kuala Terengganu',  'part-time', '017-1122027', 'nadia.halim@workshop.my'),
    ('EMP0028', 'Parts Specialist', 'Inventory',  '920219-11-5028', '1992-02-19', 'Tan',      'Wei Lun',  '2022-11-01', '99% stock accuracy',            '21 Jalan Air Jernih, Kuala Terengganu',  'part-time', '016-5566028', 'weilun.tan@workshop.my'),
    ('EMP0029', 'Parts Specialist', 'Inventory',  '950505-11-5029', '1995-05-05', 'Aziz',     'Farid',    '2023-07-20', '98% stock accuracy',            '37 Taman Gong Badak, Kuala Nerus',       'part-time', '014-3344029', 'farid.aziz@workshop.my'),
    ('EMP0030', 'Parts Specialist', 'Inventory',  '981201-11-5030', '1998-12-01', 'Raja',     'Lina',     '2024-09-01', '97% stock accuracy',            '50 Jalan Kuala Ibai, Kuala Terengganu',  'part-time', '018-5566030', 'lina.raja@workshop.my'),
    ('EMP0031', 'Parts Specialist', 'Inventory',  '010314-11-5031', '2001-03-14', 'Rashid',   'Hana',     '2025-02-01', '96% stock accuracy',            '6 Jalan Panji Alam, Kuala Terengganu',   'part-time', '019-7788031', 'hana.rashid@workshop.my'),
    ('EMP0032', 'Junior Mechanic',  'Workshop',   '030711-11-5032', '2003-07-11', 'Hussin',   'Adam',     '2026-07-01', 'Good learning progress',        '14 Kampung Seberang Takir, Kuala Nerus', 'intern',    '012-9900032', 'adam.hussin@workshop.my'),
    ('EMP0033', 'Junior Mechanic',  'Workshop',   '031020-11-5033', '2003-10-20', 'Kamal',    'Rizqi',    '2026-07-01', 'Good learning progress',        '25 Jalan Bukit Tunggal, Kuala Nerus',    'intern',    '013-2233033', 'rizqi.kamal@workshop.my'),
    ('EMP0034', 'Junior Mechanic',  'Workshop',   '040108-11-5034', '2004-01-08', 'Lee',      'Jason',    '2026-08-01', 'Good learning progress',        '31 Taman Permint Jaya, KT',              'intern',    '016-4455034', 'jason.lee@workshop.my'),
    ('EMP0035', 'Junior Mechanic',  'Workshop',   '010919-11-5035', '2001-09-19', 'Sani',     'Zaki',     '2024-02-01', 'Repeated unexcused absences',   '77 Kampung Paloh, Kuala Terengganu',     'dismissed', '017-6677035', 'zaki.sani@workshop.my');

-------------------------------------------------------------------------------
-- 2. Seed EmployeeCompensation (35 Rows - Hardcoded)
-------------------------------------------------------------------------------
INSERT INTO [dbo].[EmployeeCompensation] (
    [EmployeeID], [StartHour], [EndHour], [NormalRate], [NormalLength], [OvertimeRate]
)
VALUES
    ('EMP0001', '08:30:00', '17:30:00', 35.00, '08:00:00', 52.50),
    ('EMP0002', '08:30:00', '17:30:00', 35.00, '08:00:00', 52.50),
    ('EMP0003', '08:30:00', '17:30:00', 35.00, '08:00:00', 52.50),
    ('EMP0004', '08:30:00', '17:30:00', 25.00, '08:00:00', 37.50),
    ('EMP0005', '08:30:00', '17:30:00', 25.00, '08:00:00', 37.50),
    ('EMP0006', '08:30:00', '17:30:00', 25.00, '08:00:00', 37.50),
    ('EMP0007', '08:30:00', '17:30:00', 25.00, '08:00:00', 37.50),
    ('EMP0008', '08:30:00', '17:30:00', 25.00, '08:00:00', 37.50),
    ('EMP0009', '08:30:00', '17:30:00', 25.00, '08:00:00', 37.50),
    ('EMP0010', '08:30:00', '17:30:00', 25.00, '08:00:00', 37.50),
    ('EMP0011', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0012', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0013', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0014', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0015', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0016', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0017', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0018', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0019', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0020', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0021', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0022', '08:30:00', '17:30:00', 18.00, '08:00:00', 27.00),
    ('EMP0023', '08:30:00', '17:30:00', 16.50, '08:00:00', 24.75),
    ('EMP0024', '08:30:00', '17:30:00', 16.50, '08:00:00', 24.75),
    ('EMP0025', '08:30:00', '17:30:00', 16.50, '08:00:00', 24.75),
    ('EMP0026', '08:30:00', '17:30:00', 16.50, '08:00:00', 24.75),
    ('EMP0027', '08:30:00', '17:30:00', 16.50, '08:00:00', 24.75),
    ('EMP0028', '08:30:00', '17:30:00', 15.00, '08:00:00', 22.50),
    ('EMP0029', '08:30:00', '17:30:00', 15.00, '08:00:00', 22.50),
    ('EMP0030', '08:30:00', '17:30:00', 15.00, '08:00:00', 22.50),
    ('EMP0031', '08:30:00', '17:30:00', 15.00, '08:00:00', 22.50),
    ('EMP0032', '08:30:00', '17:30:00', 12.00, '08:00:00', 18.00),
    ('EMP0033', '08:30:00', '17:30:00', 12.00, '08:00:00', 18.00),
    ('EMP0034', '08:30:00', '17:30:00', 12.00, '08:00:00', 18.00),
    ('EMP0035', '08:30:00', '17:30:00', 12.00, '08:00:00', 18.00);

-------------------------------------------------------------------------------
-- 3. Seed EmployeeAttendance (Last 6 Months: 2026-06-30 to 2026-12-30, Mon-Fri)
-------------------------------------------------------------------------------
-------------------------------------------------------------------------------
-- 3. Add More EmployeeAttendance (6 Months: 2026-06-30 to 2026-12-30)
--    Includes Saturday shifts (Mon-Sat) & safely skips existing rows
-------------------------------------------------------------------------------
;WITH DateList AS (
    SELECT CAST('2026-06-30' AS DATE) AS AttendanceDate
    UNION ALL
    SELECT DATEADD(DAY, 1, AttendanceDate)
    FROM DateList
    WHERE AttendanceDate < CAST('2026-12-30' AS DATE)
),
WorkDays AS (
    SELECT AttendanceDate
    FROM DateList
    -- Exclude ONLY Sunday (0 = Sun, 6 = Sat regardless of @@DATEFIRST)
    WHERE ((DATEPART(WEEKDAY, AttendanceDate) + @@DATEFIRST - 1) % 7) <> 0
),
NewAttendance AS (
    SELECT
        e.[EmployeeID],
        w.[AttendanceDate],
        c.[StartHour],
        -- Simulate 0, 1, 2, or 3 hours of overtime
        DATEADD(HOUR, (ABS(CHECKSUM(e.[EmployeeID], w.[AttendanceDate])) % 4), c.[EndHour]) AS [HourEnd],
        CAST(8.0 + (ABS(CHECKSUM(e.[EmployeeID], w.[AttendanceDate])) % 4) AS DECIMAL(5, 2)) AS [TotalHour],
        c.[NormalRate],
        c.[OvertimeRate],
        CAST((ABS(CHECKSUM(e.[EmployeeID], w.[AttendanceDate])) % 4) AS DECIMAL(5, 2)) AS OTHours
    FROM [dbo].[Employee] e
    INNER JOIN [dbo].[EmployeeCompensation] c
        ON c.[EmployeeID] = e.[EmployeeID]
    CROSS JOIN WorkDays w
    WHERE w.[AttendanceDate] >= e.[EmployeeStartDate]
      AND NOT EXISTS (
          SELECT 1
          FROM [dbo].[EmployeeAttendance] a
          WHERE a.[EmployeeID] = e.[EmployeeID]
            AND a.[AttendanceDate] = w.[AttendanceDate]
      )
)
INSERT INTO [dbo].[EmployeeAttendance] (
    [EmployeeID], [AttendanceDate], [HourStart], [HourEnd], [TotalHour], [TotalPay]
)
SELECT
    [EmployeeID],
    [AttendanceDate],
    [StartHour],
    [HourEnd],
    [TotalHour],
    CAST((8.0 * [NormalRate]) + (OTHours * [OvertimeRate]) AS DECIMAL(10, 2))
FROM NewAttendance
OPTION (MAXRECURSION 366);

-------------------------------------------------------------------------------
-- 4. Seed Job (30 Hardcoded Car Jobs across 2026-07 to 2026-12)
-------------------------------------------------------------------------------
INSERT INTO [dbo].[Job] (
    [JobID], [CarPlate], [Preliminary], [PostMortem], [JobStatus],
    [StartDate], [EndDate], [CustomerName], [Cost], [Price], [Changes]
)
VALUES
    ('JOB0001', 'TBK 1042', 'Routine 10,000km service & oil change',       'Replaced engine oil, oil filter, and checked fluids.',        'Completed',     '2026-07-02', '2026-07-02', 'Azman Hassan',   140,  280, 0),
    ('JOB0002', 'WXY 8821', 'Brake pad squeaking and vibration',            'Replaced front brake pads and skimmed rotors.',               'Completed',     '2026-07-09', '2026-07-10', 'Lina Omar',      220,  450, 1),
    ('JOB0003', 'VBA 3319', 'Air-conditioning not blowing cold air',        'Recharged AC refrigerant and replaced cabin filter.',         'Completed',     '2026-07-15', '2026-07-16', 'Farid Chong',    130,  290, 0),
    ('JOB0004', 'BKP 5504', 'Check engine light on, rough idling',          'Replaced ignition coil pack and cleared ECU fault codes.',    'Completed',     '2026-07-22', '2026-07-24', 'Mei Ling Karim', 290,  580, 1),
    ('JOB0005', 'TCJ 7710', 'Suspension noise over speed bumps',            'Replaced lower arm bushings and performed alignment.',        'Completed',     '2026-07-28', '2026-07-30', 'Arif Subra',     350,  690, 2),
    ('JOB0006', 'TDA 2109', 'Routine 20,000km service',                     'Replaced engine oil, oil filter, air filter, and wipers.',    'Completed',     '2026-08-03', '2026-08-03', 'Hana Ibrahim',   190,  380, 0),
    ('JOB0007', 'WQN 6420', 'Car failing to start in the morning',          'Replaced 12V MF55B24 battery and tested alternator.',         'Completed',     '2026-08-10', '2026-08-10', 'Raj Hassan',     210,  360, 0),
    ('JOB0008', 'VCE 9912', 'Transmission jerking between gears',           'Flushed ATF fluid and replaced transmission filter.',         'Completed',     '2026-08-14', '2026-08-16', 'Nadia Omar',     320,  620, 1),
    ('JOB0009', 'BMA 4481', 'Overheating in slow traffic',                  'Flushed coolant system and replaced thermostat.',             'Completed',     '2026-08-21', '2026-08-23', 'Azman Chong',    260,  510, 1),
    ('JOB0010', 'TBY 7325', 'Rear brake pads worn out',                     'Replaced rear brake pads and bled DOT 4 brake fluid.',        'Completed',     '2026-08-28', '2026-08-28', 'Lina Karim',     175,  350, 0),
    ('JOB0011', 'WRS 1188', 'Timing belt due for replacement',              'Installed full timing belt kit and serpentine drive belt.',   'Completed',     '2026-09-02', '2026-09-04', 'Farid Subra',    420,  820, 2),
    ('JOB0012', 'VDF 5067', 'Headlight dim on driver side',                 'Upgraded both sides to H4 LED bulbs and aligned beams.',      'Completed',     '2026-09-08', '2026-09-08', 'Mei Ling Ibrahim',95,  210, 0),
    ('JOB0013', 'BNT 8234', 'Routine 40,000km major service',               'Replaced oil, all filters, spark plugs, and brake fluid.',    'Completed',     '2026-09-14', '2026-09-15', 'Arif Hassan',    310,  610, 1),
    ('JOB0014', 'TCQ 3901', 'Front shock absorber leaking oil',             'Replaced front absorber pair and checked wheel alignment.',   'Completed',     '2026-09-21', '2026-09-23', 'Hana Omar',      480,  890, 2),
    ('JOB0015', 'WKT 6643', 'Alternator battery warning light on',          'Replaced 12V 90A alternator assembly.',                       'Completed',     '2026-09-28', '2026-09-30', 'Raj Chong',      430,  780, 1),
    ('JOB0016', 'VHJ 2290', 'Routine 10,000km service & oil change',       'Replaced engine oil and oil filter.',                         'Completed',     '2026-10-05', '2026-10-05', 'Nadia Karim',    135,  270, 0),
    ('JOB0017', 'BPL 7152', 'Air-conditioning weak airflow',                'Replaced cabin air filter and topped up R134a gas.',          'Completed',     '2026-10-12', '2026-10-12', 'Azman Subra',    110,  240, 0),
    ('JOB0018', 'TDE 4819', 'Engine misfire under acceleration',            'Replaced 4 iridium spark plugs and 1 ignition coil.',         'Completed',     '2026-10-18', '2026-10-19', 'Lina Ibrahim',   280,  540, 1),
    ('JOB0019', 'WMY 9034', 'Wiper blades streaking heavily in rain',       'Replaced front wiper blade set and refilled washer fluid.',   'Completed',     '2026-10-23', '2026-10-23', 'Farid Hassan',    65,  140, 0),
    ('JOB0020', 'VKL 1578', 'Brake pedal feels spongy',                     'Flushed brake fluid DOT 4 and replaced front brake pads.',    'Completed',     '2026-10-29', '2026-10-30', 'Mei Ling Omar',  200,  410, 1),
    ('JOB0021', 'BQR 3465', 'Routine 30,000km service',                     'Replaced engine oil, oil filter, and air filter.',            'Completed',     '2026-11-04', '2026-11-04', 'Arif Chong',     175,  350, 0),
    ('JOB0022', 'TCG 8721', 'Squealing noise from engine bay at startup',   'Replaced serpentine drive belt and adjusted tension.',        'Completed',     '2026-11-10', '2026-11-11', 'Hana Karim',     120,  260, 0),
    ('JOB0023', 'WNP 5290', 'Car pulling to the left on highway',           'Replaced worn lower arm bushings and aligned wheels.',        'Completed',     '2026-11-17', '2026-11-18', 'Raj Subra',      270,  520, 1),
    ('JOB0024', 'VMX 6103', 'Battery dead after overnight parking',         'Replaced battery MF55B24 and checked parasitic draw.',        'Completed',     '2026-11-24', '2026-11-24', 'Nadia Ibrahim',  215,  370, 0),
    ('JOB0025', 'BST 9487', 'Routine 10,000km service & oil change',       'Replaced synthetic engine oil and filter.',                   'Completed',     '2026-12-01', '2026-12-01', 'Azman Hassan',   145,  290, 0),
    ('JOB0026', 'TBZ 2834', 'Check engine light intermittent',              'Diagnosed faulty ignition coil; waiting for replacement.',    'Pending Parts', '2026-12-09', NULL,         'Lina Omar',      180,  360, 1),
    ('JOB0027', 'WUV 7412', 'Front absorber knocking noise',                'Ordered KYB front absorber pair; awaiting arrival.',          'Pending Parts', '2026-12-15', NULL,         'Farid Chong',    320,  620, 1),
    ('JOB0028', 'VNP 3650', 'AC compressor not engaging',                   NULL,                                                          'In Progress',   '2026-12-22', NULL,         'Mei Ling Karim', 450,  880, 2),
    ('JOB0029', 'BKL 5129', 'Timing belt replacement package',              NULL,                                                          'In Progress',   '2026-12-28', NULL,         'Arif Subra',     390,  760, 1),
    ('JOB0030', 'TDF 8045', 'Routine 20,000km service & brake check',       NULL,                                                          'In Progress',   '2026-12-30', NULL,         'Hana Ibrahim',   190,  380, 0);

-------------------------------------------------------------------------------
-- 5. Seed Inventory (20 Auto Parts - Hardcoded)
-------------------------------------------------------------------------------
INSERT INTO [dbo].[Inventory] (
    [PartId], [PartName], [PartDescription], [PartQuantity],
    [PartCostUnit], [PartPriceUnit], [Supplier]
)
VALUES
    ('PRT0001', 'Synthetic Engine Oil 5W-30 (4L)', 'Fully synthetic motor oil',      45,  95.00, 145.00, 'Petronas Auto Parts'),
    ('PRT0002', 'Oil Filter (Universal)',          'Spin-on standard oil filter',   120,  12.00,  28.00, 'Bosch Malaysia'),
    ('PRT0003', 'Front Brake Pad Set',             'Ceramic low-dust brake pads',    30,  85.00, 160.00, 'Brembo Dist. MY'),
    ('PRT0004', 'Rear Brake Pad Set',              'Standard rear brake pads',       25,  70.00, 135.00, 'Brembo Dist. MY'),
    ('PRT0005', 'Spark Plug (Iridium)',            'Long-life iridium spark plug',   80,  28.00,  55.00, 'NGK Malaysia'),
    ('PRT0006', 'Air Filter Element',              'Engine intake air filter',       40,  22.00,  48.00, 'Denso Supply'),
    ('PRT0007', 'Cabin Air Filter',                'Activated carbon AC filter',     35,  25.00,  55.00, 'Denso Supply'),
    ('PRT0008', 'Car Battery MF55B24',             'Maintenance-free 12V battery',   18, 195.00, 290.00, 'Century Battery'),
    ('PRT0009', 'Wiper Blade Set (20"/18")',       'All-weather silicone wipers',    50,  32.00,  65.00, 'Bosch Malaysia'),
    ('PRT0010', 'Engine Coolant (1L)',             'Premixed anti-rust coolant',     60,  18.00,  35.00, 'Petronas Auto Parts'),
    ('PRT0011', 'Transmission Fluid ATF (4L)',     'Automatic transmission fluid',   22, 110.00, 180.00, 'Petronas Auto Parts'),
    ('PRT0012', 'Brake Fluid DOT 4 (500ml)',       'High-boiling-point fluid',       40,  15.00,  35.00, 'Brembo Dist. MY'),
    ('PRT0013', 'Ignition Coil Pack',              'OEM replacement coil pack',      16, 120.00, 220.00, 'Denso Supply'),
    ('PRT0014', 'Lower Arm Bushing',               'Front suspension bushing',       28,  35.00,  80.00, 'KYB Malaysia'),
    ('PRT0015', 'Absorber Front (Pair)',           'Gas-filled shock absorbers',     12, 260.00, 420.00, 'KYB Malaysia'),
    ('PRT0016', 'Timing Belt Kit',                 'Belt, tensioner, and seal',      10, 240.00, 390.00, 'Gates Asia'),
    ('PRT0017', 'Serpentine Drive Belt',           'Ribbed alternator/AC belt',      20,  45.00,  95.00, 'Gates Asia'),
    ('PRT0018', 'AC Refrigerant R134a (Can)',      'Air-conditioning gas refill',    35,  20.00,  60.00, 'Denso Supply'),
    ('PRT0019', 'Headlight Bulb H4 LED',           '6000K white LED pair',           24,  75.00, 150.00, 'Philips Auto MY'),
    ('PRT0020', 'Alternator Assembly',             '12V 90A replacement alternator',  6, 380.00, 580.00, 'Bosch Malaysia');