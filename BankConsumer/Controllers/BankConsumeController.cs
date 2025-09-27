using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using BankConsumer.Models;
using System.Net.Http;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Security.Principal;
using NuGet.Protocol.Plugins;
using System.Security.Cryptography.Xml;

namespace BankConsumer.Controllers
{
    public class BankConsumeController : Controller
    {
        private static readonly HttpClient client = new HttpClient();


        [HttpGet]
        public async Task<IActionResult> CreateGetAllDropDownsForBankPayment()
        {
            return View(new BankPaymentViewModel());
        }


        [HttpGet]
        public async Task<IActionResult> CreateSaveBankPayment(int id = 0)
        {
            var vm = new BankPaymentModel();


            vm.Id = id;
            var data = JsonConvert.SerializeObject(vm);
            var content = new StringContent(data, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7044/api/BankPayment/GetAllDropDownsForBankPayment", content);

            var Model = new BankPaymentModel();



            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<DataSet>(jsonResponse);

                if (result != null)
                {
                    foreach (DataRow row in result.Tables[0].Rows)
                    {
                        var costCenter = new VMDropdown
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            Name = row["Name"].ToString()
                        };
                        Model.Dropdowns.CostCenters.Add(costCenter);

                    }



                    foreach (DataRow row in result.Tables[1].Rows)
                    {
                        var accounts = new VMDropdown
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            Name = row["Name"].ToString(),
                            Type = row["Type"].ToString()
                        };
                        Model.Dropdowns.Accounts.Add(accounts);


                    }

                    foreach (DataRow row in result.Tables[2].Rows)
                    {
                        var modes = new VMDropdown
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            Name = row["Name"].ToString()
                        };
                        Model.Dropdowns.PaymentModes.Add(modes);
                    }

                    if (result.Tables[3].Rows.Count > 0)
                    {
                        Model.Id = Convert.ToInt32(result.Tables[3].Rows[0]["Id"]);
                        Model.BankAccount = Convert.ToInt32(result.Tables[3].Rows[0]["BankAccount"]);
                        Model.CostCenter = Convert.ToInt32(result.Tables[3].Rows[0]["CostCenter"]);
                        Model.JournalDate = Convert.ToDateTime(result.Tables[3].Rows[0]["JournalDate"]);
                        Model.PaymentMode = Convert.ToInt32(result.Tables[3].Rows[0]["PaymentMode"]);
                        Model.VoucherNo = Convert.ToString(result.Tables[3].Rows[0]["VoucherNo"]);

                    }



                    if (result.Tables[4].Rows.Count > 0)
                    {
                        foreach (DataRow row in result.Tables[4].Rows)
                        {
                            var modes = new BankPaymentDetail
                            {
                                Id = Convert.ToInt32(row["Id"]),
                                MasterId = Convert.ToInt32(row["MasterId"]),
                                //CostCenter = Convert.ToInt32(row["CostCenter"]),
                                Details = row["Details"].ToString(),
                                NominalAccount = Convert.ToInt32(row["NominalAccount"]),
                                Amount = Convert.ToDecimal(row["Amount"]),


                            };
                            Model.Banks.Add(modes);
                        }
                    }
                }
            }
            return View(Model);


        }

        [HttpPost]
        public async Task<IActionResult> CreateSaveBankPayment(BankPaymentModel vm)
        {
            try
            {
                if (!string.IsNullOrEmpty(vm.Details))
                {
                    vm.Banks = JsonConvert.DeserializeObject<List<BankPaymentDetail>>(vm.Details);

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error processing payment : {ex.Message}");
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }


            var data = JsonConvert.SerializeObject(vm);
            var content = new StringContent(data, Encoding.UTF8, "application/json");

            try
            {
                var responseMessage = await client.PostAsync("https://localhost:7044/api/BankPayment/SaveBankPayment", content);
                if (responseMessage.IsSuccessStatusCode)
                {
                    return RedirectToAction("BankPayments");
                }
                else
                {
                    var errorContent = await responseMessage.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Error: {responseMessage.StatusCode}. Details: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred. Please try again: " + ex.Message);
            }

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteBankPaymentById(int id)
        {
            try
            {
                var responseMessage = await client.DeleteAsync($"https://localhost:7044/api/BankPayment/DeletePaymentDetailAsync/{id}");
                if (responseMessage.IsSuccessStatusCode)
                {
                    return Json(new { success = true });
                   
                   
                }
                else
                {
                    return Json(new { success = false, message = "Delete operations failed" });

                                     
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, Message = $"An error occured:{ex.Message}" });
                

               
            }
          
        }
        
    
        [HttpGet]
        public async Task<IActionResult> DeleteMaster(int id)
        {
            try
            {

                var responseMessage = await client.DeleteAsync($"https://localhost:7044/api/BankPayment/DeletePaymentMasterAsync/{id}");


                if (responseMessage.IsSuccessStatusCode)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "Delete operations failed" });

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, Message = $"An error occured:{ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> BankPayments()
        {
            List<BankPaymentModel> bankPayments = new List<BankPaymentModel>();
            var client = new HttpClient();
            try
            {
                var response = await client.GetAsync("https://localhost:7044/api/BankPayment/BankPaymentsAsynce");
                if (response.IsSuccessStatusCode)
                {
                    var jsonstring = await response.Content.ReadAsStringAsync();
                    bankPayments = JsonConvert.DeserializeObject<List<BankPaymentModel>>(jsonstring)!;

                    return View(bankPayments);
                }
                else
                {
                    return View(bankPayments);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return View(bankPayments);
            }
        }




    }
}

























