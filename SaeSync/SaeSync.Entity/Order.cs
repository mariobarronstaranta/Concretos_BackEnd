using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaeSync.Entity
{
    public class Order
    {
        /**
       order_num       = 91,
       status_id       = 1,
       plant_code      = "M4",
       cust_code       = "73607",
       delivey_addrs   = "direcion de entrega",
       
       wanted_date     = "2025-08-08",
       wanted_time     = "13:30",
       mix_code        = "C070G212D28XX1N4",
       quantity        = 10,
       load_size       = 5,
       num_loads       = 2
 **/
        public int order_num;
        public int status_id;
        public string plant_code;
        public string cust_code;
        public string delivey_addrs;
        public DateTime wanted_date;
        public string wanted_time;
        public string mix_code;
        public int quantity;
        public float load_size;
        public int num_loads;
    }
}
