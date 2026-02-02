using Client.Library.Entities;
using Client.Notification.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Client.Notification.MiddlewareApi
{
    public class ClientsServiceApi(HttpClient httpclient)
    {
        public async Task<List<ResponseApi>> GetClientsByLoc()
        {
            try
            {
                var result = new List<ResponseApi>();
                var response = await httpclient.GetAsync("api/GetClientsByLoc");
                if (response.IsSuccessStatusCode)
                {
                    var ReadString = await response.Content.ReadAsStringAsync();
                    result = JsonSerializer.Deserialize<List<ResponseApi>>(ReadString);
                    return result;
                }
            }
            catch (Exception ex)
            {
                 Results.Problem(ex.Message);
            }
            return new List<ResponseApi>();
            
        }
        public async Task<List<ResponseApi2>> GetClientByDate()
        {
            try
            {
                var result = new List<ResponseApi2>();
                var response = await httpclient.GetAsync("api/GetClientsByDate");
                if (response.IsSuccessStatusCode)
                {
                    var ReadString = await response.Content.ReadAsStringAsync();
                    result = JsonSerializer.Deserialize<List<ResponseApi2>>(ReadString);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Results.Problem(ex.Message);
            }
            return new List<ResponseApi2>();
        }
        public async Task<List<ResponseUsers>> GetAllClients()
        {
            try
            {
                var result = new List<ResponseUsers>();
                var response = await httpclient.GetAsync("api/GetClients");
                if (response.IsSuccessStatusCode)
                {
                    var ReadString = await response.Content.ReadAsStringAsync();
                    result = JsonSerializer.Deserialize<List<ResponseUsers>>(ReadString);
                    return result;
                }
                
            }
            catch (Exception ex)
            {
                Results.Problem(ex.Message);
            }
            return new List<ResponseUsers>();

        }
        public async Task<ResponseValue> CreateClient([FromBody] Users model)
        {
            try
            {
                var json = JsonSerializer.Serialize(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpclient.PostAsync("api/CreateClient", content).Result;
                if (response.IsSuccessStatusCode)
                {
                    var option = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var ReadString = response.Content.ReadAsStringAsync().Result;
                     var result = JsonSerializer.Deserialize<ResponseValue>(ReadString, option);
                    return result;
                }
                else {
                    Console.WriteLine("Error", response.StatusCode);
                    //return Results.ValidationProblem();
                }
                return new ResponseValue();
            }
            catch (Exception ex)
            {
                Results.Problem(ex.Message);
            }
            return new ResponseValue();
        }
    }
}
