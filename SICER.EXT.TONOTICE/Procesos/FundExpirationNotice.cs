using SICER.EXT.TONOTICE.Herramientas;
using SICER.EXT.TONOTICE.Libreria.Dao;
using SICER.EXT.TONOTICE.Libreria.Domains;
using SICER.EXT.TONOTICE.Libreria.Enums.Domains;
using SICER.EXT.TONOTICE.Libreria.Enums.Others;
using SICER.EXT.TONOTICE.Libreria.Extensions;
using SICER.EXT.TONOTICE.Libreria.Helpers;
using SICER.EXT.TONOTICE.Libreria.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TONOTICE.Procesos
{
    public class FundExpirationNotice
    {
        public FundExpirationNotice()
        {
            string methodName = "FundExpirationNotice/FundExpirationNotice";
            List<Fund> funds;
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    funds = FundDAO.Search2(company.Id, status: (int)FundStatusEnum.Aperturado, fundType: 2 /*, dateFrom: DateTime.Now.AddDays(-15), dateTo: DateTime.Now.AddDays(2)*/);
                    if (funds == null || funds.Count <= 0) continue;

                    SendExpirationNotices(company, funds);
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
        }

        private void SendExpirationNotices(Company company, List<Fund> funds)
        {
            var nowDT = DateTime.Now;

            foreach (var fund in funds)
            {
                if (fund.DueDate.HasValue)
                {
                    TimeSpan difDays = nowDT.Date - fund.DueDate.Value.Date;

                    User ownUser = UserDAO.GetUserById(fund.IdOwnUser);

                    if (ownUser.EmployCod2.HasValue)
                    {
                        ownUser = UserDAO.GetUserById(ownUser.EmployCod2.Value);
                    }

                    if (difDays.TotalDays < 0 && difDays.TotalDays >= -3)
                    {
                        //Aún no se vence
                        SendPreExpirationNoticeEmail(company, fund, ownUser);
                    }
                    else if (difDays.TotalDays == 0)
                    {
                        //Se vence ese mismo día
                        SendExpirationNoticeEmail(company, fund, ownUser);
                    }
                    else
                    {
                        //Se encuentra vencido
                        var workflow = WorkflowDAO.GetWorkflowByIdPolicy(fund.IdPolicy);
                        var level1 = workflow.FirstOrDefault(x => x.Level == 1);
                        if (level1 != null)
                        {
                            SendPostExpirationNoticeEmail(company, fund, ownUser);
                            SendPostExpirationNoticeEmailToApprover(company, fund, ownUser, level1.ApprovName, level1.ApprovEmail);
                        }
                        else
                        {
                            SendPostExpirationNoticeEmail(company, fund, ownUser);
                        }
                    }
                }
            }
        }

        private static async void SendPreExpirationNoticeEmail(Company company, Fund fund, User ownUser)
        {
            MailModel mailModel = new MailModel()
            {
                To = ownUser.Email,
                ToName = ownUser.FirstName + " " + ownUser.LastName,
                From = null,
                IdCompany = company.Id,
                BodyMessage = new string[] {
                                        $"Hola, {ownUser.FirstName} {ownUser.LastName},",
                                        $"Se le comunica que su fondo {fund.FundCode} - {fund.FundName} se encuentra próximo a vencerse F.V. {fund.DueDate.Value.ToString("dd/MM/yyyy")}.",
                                        $"Favor de proceder con la rendición lo más pronto posible.",
                                        $"Saludos",
                                        $"SICER"
                                    },
                Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                Subject = $"SICER - Fondo {fund.FundCode} - {fund.FundName} próximo a vencerse",
                TypeMessage = (int)TypeMessageEnum.tme_confirm,
                CodStatus = null,
                LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                LinkReject = "",
                TextStatus = null
            };

            NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);
        }

        private static async void SendExpirationNoticeEmail(Company company, Fund fund, User ownUser)
        {
            MailModel mailModel = new MailModel()
            {
                To = ownUser.Email,
                ToName = ownUser.FirstName + " " + ownUser.LastName,
                From = null,
                IdCompany = company.Id,
                BodyMessage = new string[] {
                                        $"Hola, {ownUser.FirstName} {ownUser.LastName}, <br /><br />",
                                        $"Se le comunica que su fondo {fund.FundCode} - {fund.FundName} se vence hoy F.V. {fund.DueDate.Value.ToString("dd/MM/yyyy")}. <br />",
                                        $"Favor de proceder con la rendición lo más pronto posible. <br /><br />",
                                        $"Saludos <br />",
                                        $"SICER"
                                    },
                Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                Subject = $"SICER - Fondo {fund.FundCode} - {fund.FundName} vencimiento",
                TypeMessage = (int)TypeMessageEnum.tme_confirm,
                CodStatus = null,
                LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                LinkReject = "",
                TextStatus = null
            };

            NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);
        }

        private static async void SendPostExpirationNoticeEmail(Company company, Fund fund, User ownUser)
        {
            MailModel mailModel = new MailModel()
            {
                To = ownUser.Email,
                ToName = ownUser.FirstName + " " + ownUser.LastName,
                From = null,
                IdCompany = company.Id,
                BodyMessage = new string[] {
                                        $"Hola, {ownUser.FirstName} {ownUser.LastName}, <br /><br />",
                                        $"Se le comunica que su fondo {fund.FundCode} - {fund.FundName} se encuentra vencido F.V. {fund.DueDate.Value.ToString("dd/MM/yyyy")}. <br />",
                                        $"Favor de proceder con la rendición lo más pronto posible. <br /><br />",
                                        $"Saludos <br />",
                                        $"SICER"
                                    },
                Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                Subject = $"SICER - Fondo {fund.FundCode} - {fund.FundName} vencido",
                TypeMessage = (int)TypeMessageEnum.tme_confirm,
                CodStatus = null,
                LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                LinkReject = "",
                TextStatus = null
            };

            NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);
        }

        private static async void SendPostExpirationNoticeEmailToApprover(Company company, Fund fund, User ownUser, string apprName, string apprEmail)
        {
            MailModel mailModel = new MailModel()
            {
                To = apprEmail,
                ToName = apprName,
                From = null,
                IdCompany = company.Id,
                BodyMessage = new string[] {
                                        $"Hola, {apprName}, <br /><br />",
                                        $"Se le comunica que el fondo {fund.FundCode} - {fund.FundName}, perteneciente a {ownUser.FirstName} {ownUser.LastName}, se encuentra vencido F.V. {fund.DueDate.Value.ToString("dd/MM/yyyy")}. <br />",
                                        $"Favor de coordinar la rendición lo más pronto posible. <br /><br />",
                                        $"Saludos <br />",
                                        $"SICER"
                                    },
                Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                Subject = $"SICER - Fondo {fund.FundCode} - {fund.FundName} vencido",
                TypeMessage = (int)TypeMessageEnum.tme_confirm,
                CodStatus = null,
                LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                LinkReject = "",
                TextStatus = null
            };

            NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);
        }
    }
}
