using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;
using System.Transactions;

namespace BLL
{
    public class JobBs
    {
        private JobDb objDb;

        public JobBs()
        {
            objDb = new JobDb();
        }

        public IEnumerable<Job> GetAll()
        {
            return objDb.GetAll();
        }

        public IEnumerable<Job> GetBySchoolId(long Id)
        {
            return objDb.GetBySchoolId(Id);
        }

        public Job GetById(long Id)
        {
            return objDb.GetById(Id);
        }

        

        public void Insert(Job job)
        {
            objDb.Insert(job);
        }

        public void Update(Job job)
        {
            objDb.Update(job);
        }

        public void Delete(long Id)
        {
            objDb.Delete(Id);
        }

        public void ApproveOrReject(List<long> Ids, Int16 Status)
        {
            try
            {
                using (TransactionScope trans = new TransactionScope())
                {
                    foreach (long id in Ids)
                    {
                        Job job = objDb.GetById(id);
                        job.StatusType_Id = Status;
                        objDb.Update(job);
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
