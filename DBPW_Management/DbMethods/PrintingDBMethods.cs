using Imectools.PWWarehouse.Entities;
using Imectools.PWWarehouse.PWContext.Robots;
using Imectools.PWWarehouse.Shared.EntitiesEnums;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace Imectools.DBPW_Management.DbMethods
{
    public class PrintingDBMethods
    {
        protected readonly PW_WarehouseContext _dbContext;
        public PrintingDBMethods(PW_WarehouseContext dbContext)
        {
            _dbContext = dbContext;
        }
        /// <summary>
        /// Trae el siguiente registro de la cola
        /// </summary>
        /// <param name="robotId"></param>
        /// <returns></returns>
        public async Task<PRINTERS_QUEUE?> GetNextRecordAsync(int? robotId)
        {
            var query = _dbContext.PRINTERS_QUEUEs.AsQueryable();
            if (robotId.HasValue)
            {
                query = query.Where(x => x.F_ROBOT_ID == robotId && x.F_STATE == (int)(PWWHEntitiesEnums.enum_PrintersQueuesState.RequiereForPrinting))
                    .OrderBy(x => x.F_ID).Take(1);
            }
            else
            {
                query = query.Where(x => x.F_STATE == (int)(PWWHEntitiesEnums.enum_PrintersQueuesState.RequiereForPrinting))
                    .OrderBy(x => x.F_ID).Take(1);
            }
            var next = await query.FirstOrDefaultAsync();
            if (next != null)
            {
                next.F_STATE = (int)(PWWHEntitiesEnums.enum_PrintersQueuesState.BeenPrinting);
                next.F_LastModifiedDate = DateTime.Now;
                _dbContext.PRINTERS_QUEUEs.Update(next);
                await _dbContext.SaveChangesAsync();
            }
            return next;

        }

        public async Task<int?> CreateTestingRecordToPrintAsync()
        {
            try
            {
                //PRINT_SPOOLER? spool = await _dbContext.PRINT_SPOOLERs
                //    .OrderBy(x => x.F_ID)
                //    .FirstOrDefaultAsync();
                var spool = await GetRandomPrintSpoolerAsync(); // una forma de traer un reistro cualquiera

                if (spool != null)
                {
                    PRINTERS_QUEUE newPrint = new PRINTERS_QUEUE
                    {
                        F_CreatedBy = "Testing",
                        F_CreatedDate = DateTime.Now,
                        F_LABELS_TO_PRINT = 1,
                        F_PRINTER_ID = spool.F_PRINTER_ID,
                        F_STATE = (int)(PWWHEntitiesEnums.enum_PrintersQueuesState.RequiereForPrinting),
                        F_PRINT_SPOOLER_ID = spool.F_ID
                    };
                    _dbContext.PRINTERS_QUEUEs.Add(newPrint);
                    try
                    {
                        await _dbContext.SaveChangesAsync();

                        return newPrint.F_ID;
                    }
                    catch (Exception )
                    {

                        return null;
                    }

                }
                return null;
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        public async Task<PRINT_SPOOLER?> GetRandomPrintSpoolerAsync()
        {
            // Get the total count of records in the table
            int totalRecords = await _dbContext.PRINT_SPOOLERs.CountAsync();

            // Return null if there are no records
            if (totalRecords == 0)
                return null;

            // Generate a random index
            var random = new Random();
            int randomIndex = random.Next(0, totalRecords);

            // Use Skip to go to the random index and Take 1 to retrieve the record
            return await _dbContext.PRINT_SPOOLERs
                .Skip(randomIndex)
                .FirstOrDefaultAsync();
        }


        public async Task<PRINT_SPOOLER?> GetPrinterSpoolerById(long spoolerId)
        {
            return await _dbContext.PRINT_SPOOLERs.FirstOrDefaultAsync(x => x.F_ID == spoolerId);
        }

        public async Task<PRINTERS_QUEUE?> UpdatePrinterQueue(PRINTERS_QUEUE printerQueue)
        {
            try
            {
                _dbContext.PRINTERS_QUEUEs.Update(printerQueue);
                await _dbContext.SaveChangesAsync();
                return printerQueue;
            }
            catch (Exception )
            {
                return null ;
            }
        }

        //public async Task(bool Ok, string messageToSendToPrinter) ConvertToPrinterFormat()
        //{
        //    try
        //    {
        //        _dbContext.
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
    }
}
