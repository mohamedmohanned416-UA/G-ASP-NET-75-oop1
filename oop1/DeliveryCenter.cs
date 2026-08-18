using System;

namespace SmartDeliveryManagementSystem
{
    public struct DeliveryCenter
    {
        private Shipment[] shipments;
        private int currentIndex;

        public void Initialize()
        {
            shipments = new Shipment[10];
            currentIndex = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < currentIndex)
                    return shipments[index];
                return default;
            }
            set
            {
                if (index >= 0 && index < currentIndex)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < currentIndex; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null) Initialize();

            if (currentIndex < 10)
            {
                shipments[currentIndex] = shipment;
                currentIndex++;
                return true;
            }
            return false;
        }
    }
}
