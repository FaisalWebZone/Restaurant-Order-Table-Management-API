using BLL.DTOs;
using DAL;
using DAL.EF.Models;
using System.Collections.Generic;

namespace BLL.Services
{
    public class MenuItemService
    {
        DataAccessFactory factory;
        public MenuItemService(DataAccessFactory factory)
        {
            this.factory = factory;
        }

        public List<MenuItemDTO> Get()
        {
            var data = factory.MenuItemData().Get();
            return MapperConfig.GetMapper().Map<List<MenuItemDTO>>(data);
        }

        public MenuItemDTO Get(int id)
        {
            return MapperConfig.GetMapper().Map<MenuItemDTO>(factory.MenuItemData().Get(id));
        }

        public bool Create(MenuItemDTO m)
        {
            var data = MapperConfig.GetMapper().Map<MenuItem>(m);
            return factory.MenuItemData().Create(data);
        }

        public bool Update(MenuItemDTO m)
        {
            var data = MapperConfig.GetMapper().Map<MenuItem>(m);
            return factory.MenuItemData().Update(data);
        }

        public bool Delete(int id)
        {
            return factory.MenuItemData().Delete(id);
        }
    }
}
