using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Data
{
    public class SmartLmsAdoNet
    {

        private string connectString = @"Server=localhost\SQLEXPRESS; 
                                       Database=SmartLearnADO; Trusted_Connection=True;";

        public void getStudentsFromDB()
        {
            using (SqlConnection sqlConnect = new SqlConnection(connectString))
            {
                try
                {
                    
                    string sqlQuery = "Select * from Users where UserType = 'Student'";
                    SqlCommand sqlCommand = new SqlCommand(sqlQuery, sqlConnect);
                    SqlDataReader reader = sqlCommand.ExecuteReader();

                    while (reader.Read())
                    {
                        int userId = reader.GetInt32(0);
                        string username = reader.GetString(1);
                        string email = reader.GetString(2);

                        Console.WriteLine(userId + "  ---  "+ username + " ------ " + email);
                    }
                    reader.Close();

                } catch (Exception e)
                { 
                    Console.WriteLine(e.Message);
                }
            }
        }

        public void addStudenttoAdoDatabase(string username, string email, string passwordhash,string userType)
        {
            using (SqlConnection sqlConnect = new SqlConnection(connectString))
            {
                try
                {
                    sqlConnect.Open();

                    string checkEmailQuery = "Select Count(*) from Users Where email = @email";
                    SqlCommand checkCommand = new SqlCommand(checkEmailQuery, sqlConnect);
                    checkCommand.Parameters.AddWithValue("@email", email);

                    int checkEmailExists = (int)checkCommand.ExecuteScalar();

                    if (checkEmailExists > 0)
                    {
                        Console.WriteLine("\n This email already exists. Try with a different Email.");
                        return;

                    } else
                    {
                        string insertQuery = "INSERT INTO Users (UserName, Email, PasswordHash, UserType) " +
                                 "VALUES (@userName, @email, @passwordhash, @userType)";

                        using (SqlCommand insertCommand = new SqlCommand(insertQuery, sqlConnect))
                        {
                            // ??? Using Parameters to prevent SQL Injection ??? Explain
                            insertCommand.Parameters.AddWithValue("@userName", username);
                            insertCommand.Parameters.AddWithValue("@email", email);
                            insertCommand.Parameters.AddWithValue("@passwordhash", passwordhash); 
                            insertCommand.Parameters.AddWithValue("@userType", userType);

                            int rowsAffected = insertCommand.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                Console.WriteLine("Student added successfully!");
                            }
                        }

                        }
                }
                catch (Exception e)
                {

                }
            }
        }

        public void getInstructorDataFromDB()
        {

        }
    }

}

