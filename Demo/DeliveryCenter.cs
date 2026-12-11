
namespace Demo
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;


        public DeliveryCenter ()
        {
            shipments = new Shipment[10];
            count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];

                return default;
            }

            set
            {
                if (index >= 0 && index < count)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (count >= shipments.Length)
                return false;

            shipments[count] = shipment;
            count++;

            return true;
        }
    }
}
