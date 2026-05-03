using AutoMapper;
using BLL.DTOs;
using DAL.EF.Models;

namespace BLL
{
    public class MapperConfig
    {
        static MapperConfiguration cfg = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Table, TableDTO>().ReverseMap();
            cfg.CreateMap<MenuItem, MenuItemDTO>().ReverseMap();
            cfg.CreateMap<Order, OrderDTO>().ReverseMap();
        });

        public static Mapper GetMapper()
        {
            return new Mapper(cfg);
        }
    }
}

