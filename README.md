# Procedure to create database
1. Create a Service based database, name it WorkshopDatabase.mdf in folder: 'Database'
2. View > Server Explorer
3. Add connection, select WorkshopDatabase.mdf
4. Go to Database > DatabaseCreator.sql
5. Run it
6. Do insert data procedure in redo database steps

# IMPORTANT
1. Go to Server Explorer
2. Right click on database and select property
3. Copy connection string
4. GOTO Config.txt
5. Replace ConnStr with that paste

# Procedure to redo database
## 1 Delete the intended database
1. goto SQL Server Object Explorer
2. choose the intended database (make sure it is WORKSHOP.mdf)
3. right click and choose delete

## 2. Create a new database entity
1. goto Solution Explorer
2. goto Database > DatabaseCreator.sql
3. At the drop down menu on top, choose directory/WORKSHOP.mdf
4. Run without debugging (hollow green run)

## 3. Insert data
1. Run app and start from frmDebugMenu
2. Press delete everything button to clear the database
3. Press load data button to insert the data into the database

## 4. Test the inserted data
1. choose a entity from the list
2. press see data
3. confirm data is there

