using BLL.DTOs;
using DAL;
using DAL.EF.Models;
using System.Collections.Generic;

namespace BLL.Services
{
    public class TableService
    {
        DataAccessFactory factory;
        public TableService(DataAccessFactory factory)
        {
            this.factory = factory;
        }

        public List<TableDTO> Get()
        {
            var data = factory.TableData().Get();
            return MapperConfig.GetMapper().Map<List<TableDTO>>(data);
        }

        public TableDTO Get(int id)
        {
            return MapperConfig.GetMapper().Map<TableDTO>(factory.TableData().Get(id));
        }

        public bool Create(TableDTO t)
        {
            var data = MapperConfig.GetMapper().Map<Table>(t);
            return factory.TableData().Create(data);
        }

        public bool Update(TableDTO t)
        {
            var data = MapperConfig.GetMapper().Map<Table>(t);
            return factory.TableData().Update(data);
        }

        public bool Delete(int id)
        {
            return factory.TableData().Delete(id);
        }
    }
}
