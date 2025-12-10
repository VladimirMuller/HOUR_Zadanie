using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Globalization;
using System.Net.NetworkInformation;

namespace HOUR_Zadanie.Services
{
    public class TravelOrderService : ITravelOrderService
    {
        private Database database;
        public TravelOrderService(Database database)
        {
            this.database = database;
        }

        public async Task<int> CreateTravelOrderAsync(Models.TravelOrderModelView travelOrder)
        {
            using (SqlConnection connection = database.CreateConnection())
            {
                await connection.OpenAsync();

                using (SqlCommand command = new ("dbo.TravelOrderCreate", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@EmployeeId", int.Parse(travelOrder.EmployeeId!)); 
                    command.Parameters.AddWithValue("@StartCityId", travelOrder.StartCityId);
                    command.Parameters.AddWithValue("@EndCityId" , travelOrder.EndCityId);
                    command.Parameters.AddWithValue("@Started", travelOrder.Started);
                    command.Parameters.AddWithValue("@Ended", travelOrder.Ended);
                    command.Parameters.AddWithValue("@Car", travelOrder.Car); 
                    command.Parameters.AddWithValue("@Bus", travelOrder.Bus);   
                    command.Parameters.AddWithValue("@PublicTransport", travelOrder.PublicTransport);
                    command.Parameters.AddWithValue("@OnFoot", travelOrder.OnFoot);
                    command.Parameters.AddWithValue("@Train", travelOrder.Train);
                    command.Parameters.AddWithValue("@Taxi", travelOrder.Taxi);
                    command.Parameters.AddWithValue("@Airplane", travelOrder.Airplane);
                    command.Parameters.AddWithValue("@Status", travelOrder.Status); 

                    await command.ExecuteNonQueryAsync();
                }
            }

            return 0;
        }

        public async Task UpdateTravelOrderAsync(Models.TravelOrderModelView travelOrder)
        {
            using (SqlConnection connection = database.CreateConnection())
            {
                await connection.OpenAsync();
                using (SqlCommand command = new ("dbo.TravelOrderUpdate", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Id", int.Parse(travelOrder.Id!));
                    command.Parameters.AddWithValue("@EmployeeId", int.Parse(travelOrder.EmployeeId!));
                    command.Parameters.AddWithValue("@StartCityId", travelOrder.StartCityId);
                    command.Parameters.AddWithValue("@EndCityId", travelOrder.EndCityId);
                    command.Parameters.AddWithValue("@Started", travelOrder.Started);
                    command.Parameters.AddWithValue("@Ended", travelOrder.Ended);
                    command.Parameters.AddWithValue("@Car", travelOrder.Car);
                    command.Parameters.AddWithValue("@Bus", travelOrder.Bus);
                    command.Parameters.AddWithValue("@PublicTransport", travelOrder.PublicTransport);
                    command.Parameters.AddWithValue("@OnFoot", travelOrder.OnFoot);
                    command.Parameters.AddWithValue("@Train", travelOrder.Train);
                    command.Parameters.AddWithValue("@Taxi", travelOrder.Taxi);
                    command.Parameters.AddWithValue("@Airplane", travelOrder.Airplane);
                    command.Parameters.AddWithValue("@Status", travelOrder.Status);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        private static Models.TravelOrderModelView MapTravelOrder(SqlDataReader reader)
        {
            return new Models.TravelOrderModelView()
            {
                Id = reader.GetInt32("Id").ToString(),
                Created = reader.GetDateTime("Created"),

                // Employee
                EmployeeId = reader.GetInt32("EmployeeId").ToString(),
                PersonalNumber = reader.GetString("PersonalNumber"),
                FirstName = reader.GetString("FirstName"),
                Surname = reader.GetString("Surname"),
                BirthDatum = DateOnly.FromDateTime(reader.GetDateTime("BirthDatum")),
                BirthNumber = reader.GetString("BirthNumber"),

                // StartCity
                StartCityId = reader.GetInt32("StartCityId").ToString(),
                StartCityName = reader.GetString("StartCityName"),
                StartCityCountry = reader.GetString("StartCityCountry"),
                StartCityLatitude = reader.GetDouble("StartCityLatitude").ToString(CultureInfo.InvariantCulture),
                StartCityLongitude = reader.GetDouble("StartCityLongitude").ToString(CultureInfo.InvariantCulture),

                // EndCity
                EndCityId = reader.GetInt32("EndCityId").ToString(),
                EndCityName = reader.GetString("EndCityName"),
                EndCityCountry = reader.GetString("EndCityCountry"),
                EndCityLatitude = reader.GetDouble("EndCityLatitude").ToString(CultureInfo.InvariantCulture),
                EndCityLongitude = reader.GetDouble("EndCityLongitude").ToString(CultureInfo.InvariantCulture),

                Started = reader.GetDateTime("Started"),
                StartedTime = TimeOnly.FromTimeSpan( reader.GetDateTime("Started").TimeOfDay),

                Ended = reader.GetDateTime("Ended"),
                EndedTime = TimeOnly.FromTimeSpan(reader.GetDateTime("Ended").TimeOfDay),

                Car = reader.GetBoolean("Car"),
                Bus = reader.GetBoolean("Bus"),
                PublicTransport = reader.GetBoolean("PublicTransport"),
                OnFoot = reader.GetBoolean("OnFoot"),
                Train = reader.GetBoolean("Train"),
                Taxi = reader.GetBoolean("Taxi"),
                Airplane = reader.GetBoolean("Airplane"),
                Status = reader.GetString("Status")
            };
        }

        public async Task<List<Models.TravelOrderModelView>> GetAllTravelOrdersAsync()
        {
            List<Models.TravelOrderModelView> data = new();

            using (SqlConnection connection = database.CreateConnection())
            {
                await connection.OpenAsync();

                using (SqlCommand command = new("dbo.TravelOrderGet", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            data.Add(MapTravelOrder(reader));
                        }
                    }
                }
            }

            return data;
        }

        public async Task<Models.TravelOrderModelView?> GetTravelOrderByIdAsync(int id)
        {
            Models.TravelOrderModelView? travelOrder = null;

            using (SqlConnection connection = database.CreateConnection())
            {
                await connection.OpenAsync();

                using (SqlCommand command = new ("dbo.TravelOrderGet", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            travelOrder = MapTravelOrder(reader);
                        }
                    }
                }
            }
                
            return travelOrder;
        }

        public async Task DeleteTravelOrderByIdAsync(int id)
        {
            using (SqlConnection connection = database.CreateConnection())
            {
                await connection.OpenAsync();

                using (SqlCommand command = new("dbo.TravelOrderDelete", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Id", id);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task<List<Models.City>> GetAllCitiesAsync()
        {
            List<Models.City> cities = new ();

            using (SqlConnection connection = database.CreateConnection())
            {
                await connection.OpenAsync();

                using (SqlCommand command = new("SELECT id, [Name], [Country], [Location].Lat AS Lat, [Location].Long AS Long FROM dbo.City WITH(NOLOCK)", connection))
                {
                    command.CommandType = CommandType.Text;

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            cities.Add(new Models.City(
                                Id: reader.GetInt32("id"),
                                Name: reader.GetString("Name"),
                                Country: reader.GetString("Country"),
                                Latitude: reader.GetDouble("Lat"),
                                Longitude: reader.GetDouble("Long")));
                        }
                    }
                }
            }

            return cities;
        }

        public async Task<List<Models.Employee>> GetAllEmployeesAsync() 
        {
            List<Models.Employee> employees = new();

            using (SqlConnection connection = database.CreateConnection())
            {
                await connection.OpenAsync();

                using (SqlCommand command = new ("SELECT Id,PersonalNumber,FirstName,Surname,BirthDatum,BirthNumber FROM dbo.Employee WITH(NOLOCK)", connection))
                {
                    command.CommandType = CommandType.Text;

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            employees.Add(new Models.Employee(
                                Id: reader.GetInt32("id"),
                                PersonalNumber: reader.GetString("PersonalNumber"),
                                FirstName: reader.GetString("FirstName"),
                                Surname: reader.GetString("Surname"),
                                BirthDatum: DateOnly.FromDateTime(reader.GetDateTime("BirthDatum")),
                                BirthNumber: reader["BirthNumber"].ToString()));
                        }
                    }
                }
            }

            return employees;
        }
    }
}
