using BLL.DTOs;
using DAL;
using DAL.EF.Models;
using System.Collections.Generic;

namespace BLL.Services
{
    public class OrderService
    {
        DataAccessFactory factory;

        public OrderService(DataAccessFactory factory)
        {
            this.factory = factory;
        }
        public List<OrderDTO> Get()
        {
            var data = factory.OrderData().Get();
            return MapperConfig.GetMapper().Map<List<OrderDTO>>(data);
        }

        public OrderDTO Get(int id)
        {
            var data = factory.OrderData().Get(id);
            return MapperConfig.GetMapper().Map<OrderDTO>(data);
        }

        public bool Create(OrderDTO o)
        {
            var data = MapperConfig.GetMapper().Map<Order>(o);
            return factory.OrderData().Create(data);
        }

        public bool Update(OrderDTO o)
        {
            var data = MapperConfig.GetMapper().Map<Order>(o);
            return factory.OrderData().Update(data);
        }

        public bool Delete(int id)
        {
            return factory.OrderData().Delete(id);
        }

      
        public List<OrderDTO> GetOrdersByTable(int tableId)
        {
            var data = factory.OrderFeature().GetOrdersByTable(tableId);
            return MapperConfig.GetMapper().Map<List<OrderDTO>>(data);
        }

        public List<OrderDTO> GetOrdersByMenuItem(int menuItemId)
        {
            var data = factory.OrderFeature().GetOrdersByMenuItem(menuItemId);
            return MapperConfig.GetMapper().Map<List<OrderDTO>>(data);
        }

        public decimal TotalBilling()
        {
            return factory.OrderFeature().TotalBilling();
        }

        public MenuItemDTO MostOrderedMenuItem()
        {
            var data = factory.OrderFeature().MostOrderedMenuItem();
            return MapperConfig.GetMapper().Map<MenuItemDTO>(data);
        }

        public TableDTO TableWithMostOrders()
        {
            var data = factory.OrderFeature().TableWithMostOrders();
            return MapperConfig.GetMapper().Map<TableDTO>(data);
        }
    }
}
