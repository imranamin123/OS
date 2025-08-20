using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DTO;
using DAL;

namespace BLL
{
    public class SchoolBs
    {
        private SchoolDb objBs;

        public SchoolBs()
        {
            objBs = new SchoolDb();
        }
        
        public IEnumerable<School> GetAll()
        {
            return objBs.GetAll();
        }
        public School GetById(long Id)
        {
            return objBs.GetById(Id);
        }
        public void Insert(School school)
        {
            objBs.Insert(school);
        }

        public void Update(School school)
        {
            objBs.Update(school);
        }

        public void Delete(long Id)
        {
            objBs.Delete(Id);
        }

        public void ApproveOrReject(List<long> Ids, Int16 Status)
        {
            try
            {
                using (TransactionScope trans = new TransactionScope())
                {
                    foreach (long id in Ids)
                    {
                        School school = objBs.GetById(id);
                        school.StatusType_Id = Status;
                        objBs.Update(school);
                    }
                    trans.Complete();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
