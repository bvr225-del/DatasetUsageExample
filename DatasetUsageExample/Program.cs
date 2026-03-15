using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace DatasetUsageExample
{
    internal class Program
    {//If any class is created by the programmer that class we called "userdefined class".
     //if any class is provided by c# team (or) microsof team that class we called as "preddefined class".
     //Predefined class already developed,we just import the namespace ad we will use in our code.
        static void Main(string[] args)
        {
            /* Expected data:

           IndianCricketTeam:  //Table
               CricketerID		        CricketerName      Strength       
               1			        	    Sachin          Bat
               2			            	Ms Dhoni        wk/Bat
               3                            V.Kohli          bat
               4                            Sehwag           bat
               5                            J.Bumrah         bowl
               6                            Kumble           spin
               7                            Rohit            bat
               8                            S.Ganguly        bat(c)
               9                            Yuvaraj          All Rounder
              10                            KapilDev         All Rounder
              11                            ZaheerKhan       bowl
              

            AustralianCricketTeam: //Table
              CricketerID		        CricketerName         Strength  
            
               1			        	    Don Bradman          Bat
               2			            	Stevewagh           bat(c)
               3                            A.symonds           All Rounder
               4                            R.Ponting           bat
               5                            Mc.Grath            bowl
               6                            ShaneWarne          spin
               7                            steve smith         bat
               8                            A.Gilchrist        bat/wk
               9                            M.Clerk          All Rounder
              10                            BrettLee         bowl
              11                            M.Bevan          ALL rounder

           */
            //Step1:
            //creating object for  dataset.Dataset is a temperory in memory area at c# side.
            //Dataset stores datatables.(Inside Dataset we will store datatables).
            //once Datatables  strored in Datset index will maintain from 0.
            DataSet ds = new DataSet();//it is one conatiner.it will store Datatables(it is a table structure).

            //Step2://creating 2 tables(IndianCricketTeam and AustralianCricketTeam)
            //this is way way creating the table at ado.net level.//it is reperesents one table with inmemeory data.
            //DataTable stores the table structure.same like sql table.
            //TableName property used to set the Name for dataTable.
            //By using DataTable class we are creating the tables at c# programming side.
            DataTable dt1 = new DataTable() { TableName = "IndianCricketTeam" };//this is one table
            DataTable dt2 = new DataTable() { TableName = "AustralianCricketTeam" };//this is one table

            //step3:create the columns for our table
            //creating 3 columns for (IndianCricketTeam) Table
            //By using DataColumn class we are creating the columns at c# programming side.
            DataColumn col1 = new DataColumn() { ColumnName = "CricketerID", DataType = typeof(int) };
            DataColumn col2 = new DataColumn() { ColumnName = "CricketerName", DataType = typeof(string) };
            DataColumn col3 = new DataColumn() { ColumnName = "Strength", DataType = typeof(string) };

            //creating 3 columns for (AustralianCricketTeam) Table
            //By using DataColumn class we are creating the columns at c# programming side.
            DataColumn col4 = new DataColumn() { ColumnName = "CricketerID", DataType = typeof(int) };
            DataColumn col5 = new DataColumn() { ColumnName = "CricketerName", DataType = typeof(string) };
            DataColumn col6 = new DataColumn() { ColumnName = "Strength", DataType = typeof(string) };


            //step4:Adding the columns for Datatable1.(because we need to prepare the table structure.we need columns also)

            //adding columns to table1
            dt1.Columns.Add(col1);
            dt1.Columns.Add(col2);
            dt1.Columns.Add(col3);

            //adding columns to table2
            dt2.Columns.Add(col4);
            dt2.Columns.Add(col5);
            dt2.Columns.Add(col6);
            //****************now tables and columns will ready.you can check in DataTable Viualizer window.*********
            //step4://To insert the Data First we need to create the rows.
            //datarow is a class it represents the row data.

            //creating 11 rows for table1(IndianCricketTeam)
            DataRow drow1 = dt1.NewRow();//NewRow() method will create the NewRow in Datatable.
            DataRow drow2 = dt1.NewRow();//it creates the new  row for inserting the data
            DataRow drow3 = dt1.NewRow();
            DataRow drow4 = dt1.NewRow();
            DataRow drow5 = dt1.NewRow();
            DataRow drow6 = dt1.NewRow();
            DataRow drow7 = dt1.NewRow();
            DataRow drow8 = dt1.NewRow();
            DataRow drow9 = dt1.NewRow();
            DataRow drow10 = dt1.NewRow();
            DataRow drow11 = dt1.NewRow();

            //creating 11 rows for table2(AustralianCricketTeam)
            DataRow row1 = dt2.NewRow();//Empty rows we will create.fir st create th empty row in datatable after that we will insert the data to that row.
            DataRow row2 = dt2.NewRow();
            DataRow row3 = dt2.NewRow();
            DataRow row4 = dt2.NewRow();
            DataRow row5 = dt2.NewRow();
            DataRow row6 = dt2.NewRow();
            DataRow row7 = dt2.NewRow();
            DataRow row8 = dt2.NewRow();
            DataRow row9 = dt2.NewRow();
            DataRow row10 = dt2.NewRow();
            DataRow row11 = dt2.NewRow();

            //adding rows to table1
            dt1.Rows.Add(drow1);
            dt1.Rows.Add(drow2);
            dt1.Rows.Add(drow3);
            dt1.Rows.Add(drow4);
            dt1.Rows.Add(drow5);
            dt1.Rows.Add(drow6);
            dt1.Rows.Add(drow7);
            dt1.Rows.Add(drow8);
            dt1.Rows.Add(drow9);
            dt1.Rows.Add(drow10);
            dt1.Rows.Add(drow11);

            //adding rows to table1
            dt2.Rows.Add(row1);
            dt2.Rows.Add(row2);
            dt2.Rows.Add(row3);
            dt2.Rows.Add(row4);
            dt2.Rows.Add(row5);
            dt2.Rows.Add(row6);
            dt2.Rows.Add(row7);
            dt2.Rows.Add(row8);
            dt2.Rows.Add(row9);
            dt2.Rows.Add(row10);
            dt2.Rows.Add(row11);




            //adding tables to dataset
            ds.Tables.Add(dt1);
            ds.Tables.Add(dt2);


            //step6:adding the data to datatable rows ,by using below process.

            //setting data in table1
            dt1.Rows[0]["CricketerID"] = 1;
            dt1.Rows[0]["CricketerName"] = "Sachin";
            dt1.Rows[0]["Strength"] = "Bat";
            dt1.Rows[1]["CricketerID"] = 2;
            dt1.Rows[1]["CricketerName"] = "MS dhoni";
            dt1.Rows[1]["Strength"] = "Bat/wk";
            dt1.Rows[2]["CricketerID"] = 3;
            dt1.Rows[2]["CricketerName"] = "Sehwag";
            dt1.Rows[2]["Strength"] = "Bat";
            dt1.Rows[3]["CricketerID"] = 4;
            dt1.Rows[3]["CricketerName"] = "V.Kohli";
            dt1.Rows[3]["Strength"] = "Bat";
            dt1.Rows[4]["CricketerID"] = 5;
            dt1.Rows[4]["CricketerName"] = "J.Bumrah";
            dt1.Rows[4]["Strength"] = "Bowl";
            dt1.Rows[5]["CricketerID"] = 6;
            dt1.Rows[5]["CricketerName"] = "Kumble";
            dt1.Rows[5]["Strength"] = "spin";
            dt1.Rows[6]["CricketerID"] = 7;
            dt1.Rows[6]["CricketerName"] = "Rohit";
            dt1.Rows[6]["Strength"] = "Bat";
            dt1.Rows[7]["CricketerID"] = 8;
            dt1.Rows[7]["CricketerName"] = "S.Ganguly(c)";
            dt1.Rows[7]["Strength"] = "Bat";
            dt1.Rows[8]["CricketerID"] = 9;
            dt1.Rows[8]["CricketerName"] = "YuvaRaj";
            dt1.Rows[8]["Strength"] = "All Rounder";
            dt1.Rows[9]["CricketerID"] = 10;
            dt1.Rows[9]["CricketerName"] = "KapilDev";
            dt1.Rows[9]["Strength"] = "All Rounder";
            dt1.Rows[10]["CricketerID"] = 11;
            dt1.Rows[10]["CricketerName"] = "Zaheer khan";
            dt1.Rows[10]["Strength"] = "Bowl";


            //setting data in table2
            dt2.Rows[0]["CricketerID"] = 1;
            dt2.Rows[0]["CricketerName"] = " Don Bradman ";
            dt2.Rows[0]["Strength"] = "Bat";
            dt2.Rows[1]["CricketerID"] = 2;
            dt2.Rows[1]["CricketerName"] = "SteveWagh";
            dt2.Rows[1]["Strength"] = "Bat(c)";
            dt2.Rows[2]["CricketerID"] = 3;
            dt2.Rows[2]["CricketerName"] = "A.symonds";
            dt2.Rows[2]["Strength"] = "All Rounder";
            dt2.Rows[3]["CricketerID"] = 4;
            dt2.Rows[3]["CricketerName"] = "R.Ponting ";
            dt2.Rows[3]["Strength"] = "Bat";
            dt2.Rows[4]["CricketerID"] = 5;
            dt2.Rows[4]["CricketerName"] = " Mc.Grath ";
            dt2.Rows[4]["Strength"] = "Bowl";
            dt2.Rows[5]["CricketerID"] = 6;
            dt2.Rows[5]["CricketerName"] = "ShaneWarne";
            dt2.Rows[5]["Strength"] = "spin";
            dt2.Rows[6]["CricketerID"] = 7;
            dt2.Rows[6]["CricketerName"] = "steve smith";
            dt2.Rows[6]["Strength"] = "Bat";
            dt2.Rows[7]["CricketerID"] = 8;
            dt2.Rows[7]["CricketerName"] = " A.Gilchrist";
            dt2.Rows[7]["Strength"] = "Bat/wk";
            dt2.Rows[8]["CricketerID"] = 9;
            dt2.Rows[8]["CricketerName"] = "M.Clerk";
            dt2.Rows[8]["Strength"] = "All Rounder";
            dt2.Rows[9]["CricketerID"] = 10;
            dt2.Rows[9]["CricketerName"] = "BrettLee";
            dt2.Rows[9]["Strength"] = "Bowl";
            dt2.Rows[10]["CricketerID"] = 11;
            dt2.Rows[10]["CricketerName"] = " M.Bevan";
            dt2.Rows[10]["Strength"] = "All Rounder";

            //getting data from table1
            Console.WriteLine(dt1.TableName + ": ");
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                Console.WriteLine(dt1.Rows[i]["CricketerID"] + ", " + dt1.Rows[i]["CricketerName"] + ", " + dt1.Rows[i]["Strength"]);
            }
            Console.WriteLine();

            //getting data from table2
            Console.WriteLine(dt2.TableName + ": ");
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                Console.WriteLine(dt2.Rows[i]["CricketerID"] + ", " + dt2.Rows[i]["CricketerName"] + ", " + dt2.Rows[i]["Strength"]);
            }

           
            Console.ReadKey();


        }
    }
}
/* output:
 * IndianCricketTeam:
1, Sachin, Bat
2, MS dhoni, Bat/wk
3, Sehwag, Bat
4, V.Kohli, Bat
5, J.Bumrah, Bowl
6, Kumble, spin
7, Rohit, Bat
8, S.Ganguly(c), Bat
9, YuvaRaj, All Rounder
10, KapilDev, All Rounder
11, Zaheer khan, Bowl

AustralianCricketTeam:
1,  Don Bradman , Bat
2, SteveWagh, Bat(c)
3, A.symonds, All Rounder
4, R.Ponting , Bat
5,  Mc.Grath , Bowl
6, ShaneWarne, spin
7, steve smith, Bat
8,  A.Gilchrist, Bat/wk
9, M.Clerk, All Rounder
10, BrettLee, Bowl
11,  M.Bevan, All Rounder
*/