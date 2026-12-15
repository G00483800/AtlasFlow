namespace AtlasFlow.Pins
{

    //This class will be used to represent a single country on the whole map 
    public class CountryPin {

        //Country code which will be usefull for map clicks so we can understand what user selected
        public String Code { get; set; } = string.Empty;

        //Name of country which will used for user to look for it, or just to be shown
        public String Name { get; set; } = string.Empty;

        //Lontitude coordinate used to find an vertical position on the map (-90 to 90)
        public double Latitude { get; set; }

        //Longitude coordinate used to find an horizontal position on the map (-180 to 180)
        public double Longitude { get; set; }

        //Empty constructor for creating empty instance first
        public CountryPin() {
        
        }

        //Constructor to initialize all properties in one line
        public CountryPin(string code, string name, double latitude, double longitude) {

            Code = code;
            Name = name;
            Latitude = latitude;
            Longitude = longitude;

        }
        
    }

}
