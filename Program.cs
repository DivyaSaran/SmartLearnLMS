// See https://aka.ms/new-console-template for more information



using SmartLearnLMS;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Runtime.InteropServices.Marshalling;



namespace SmartLearnLMS
{
    class SmartLearn
    {

        public static void Main(string[] args)
        {
            
            
            List<(string,string,string,string,string)> userdetails = new();            

            MainMenu.displayMainMenu();
            MainMenu.userChoice();
            Console.WriteLine("\n If you are a guest, you can search for courses that interests you. Please select Y/N");
            String guestSearch = Console.ReadLine();

            if (guestSearch != null && (guestSearch.ToUpper() == "Y" || guestSearch.ToUpper() == "YES"))
            {
                Console.WriteLine("\n Enter the course you wish to search for. \n");
                String wordSearch = Console.ReadLine();
                Courses.searchCourse(wordSearch);
            }
        }
    }



}
























