using UserManag.EFModels;
using UserManag.Models.Helper;
using UserManag.Utils;
using UserManag.Utils.Settings;
using UserManag.Utils;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Bcpg;
using System.Dynamic;

namespace UserManag.BLogic.Helper
{


    public interface IBLDDHelper
    {

        public dynamic GetDropDownlists(List<string> name);
        //public dynamic GetAminitieslists(List<string> name);


    }


    public class BLDDLHelper : IBLDDHelper
    {


        private readonly UmsContext _context;

        public BLDDLHelper(
           UmsContext context
       )
        {
            _context = context;
        }

        public dynamic GetDropDownlists(List<string> names)
        {
            var result = new ExpandoObject();
            var resultDict = result as IDictionary<string, object>;

            foreach (var dllName in names)
            {
                switch (dllName.ToLower())
                {
                    case "organization":
                        resultDict["organization"] = _context.AppOrganizations.Select(s => new {
                            Id = s.Id,
                            Name = s.Name
                        }).ToList();
                        break;
                    case "department":
                        resultDict["department"] = _context.AppDepartments.Select(s => new {
                            Id = s.Id,
                            Name = s.DepartmentName
                        }).ToList();
                        break;
           
                  
                    case "users":
                        resultDict["users"] = _context.AppUsers.Select(s => new {
                            Id = s.Id,
                            Name = s.Firstname + " " +  s.Lastname
                        }).ToList();

                        break;


                    default:
                        
                        break;
                }
            }

            return result;

        }

    }
}
