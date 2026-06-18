// See https://aka.ms/new-console-template for more information



using SmartLearnLMS;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Runtime.InteropServices.Marshalling;
using SmartLearnLMS.Data;



namespace SmartLearnLMS
{
    class SmartLearn
    {

        private string connectStringADO = @"Server=localhost\SQLEXPRESS; 
                                       Database=SmartLearnADO; Trusted_Connection=True;";
        public static void Main(string[] args)
        {

            MainMenu.displayMainMenu();
            MainMenu.userChoice();


            var smartLearnAdo = new SmartLmsAdoNet();
            smartLearnAdo.getStudentsFromDB();
            smartLearnAdo.addStudenttoAdoDatabase("Mikhael","Mikhael@gmail.com","Mikhael_9","Student");

        }
    }



}
























