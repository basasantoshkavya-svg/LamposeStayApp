

//// 🔥 GLOBAL VARIABLES
//let dotNetHelper;
//let map;
//let marker;

//// 🔥 SET BLAZOR REFERENCE
//window.setDotNetHelper = function (helper) {
//    dotNetHelper = helper;
//};

//// 🔥 INIT MAP
//window.initMap = function () {

//    const defaultLocation = { lat: 17.6868, lng: 83.2185 };

//    map = new google.maps.Map(document.getElementById("map"), {
//        zoom: 15,
//        center: defaultLocation,
//    });

//    marker = new google.maps.Marker({
//        position: defaultLocation,
//        map: map,
//        draggable: true
//    });

//    // ✅ CLICK ON MAP
//    map.addListener("click", function (e) {

//        const lat = e.latLng.lat();
//        const lng = e.latLng.lng();

//        marker.setPosition(e.latLng);
//        map.setCenter(e.latLng);

//        getAddress(lat, lng);
//    });
//};



//// 🔥 THIS WILL BE CALLED FROM C# (HYBRID FIX)
//window.setLocationFromDotNet = function (lat, lng) {

//    const location = { lat: lat, lng: lng };

//    // Move map
//    map.setCenter(location);
//    marker.setPosition(location);

//    // Get address
//    getAddress(lat, lng);
//};



//// 🔥 KEEP THIS (FOR WEB)
//window.getCurrentLocation = function () {

//    if (!navigator.geolocation) {
//        alert("Geolocation not supported");
//        return;
//    }

//    navigator.geolocation.getCurrentPosition(function (position) {

//        const lat = position.coords.latitude;
//        const lng = position.coords.longitude;

//        const location = { lat: lat, lng: lng };

//        map.setCenter(location);
//        marker.setPosition(location);

//        getAddress(lat, lng);

//    }, function (error) {
//        alert(error.message);
//    });
//};



//// 🔥 FREE REVERSE GEOCODING (NO BILLING)
//async function getAddress(lat, lng) {

//    try {
//        const res = await fetch(
//            `https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}`
//        );

//        const data = await res.json();

//        let city = data.address.city || data.address.town || data.address.village || "";
//        let state = data.address.state || "";
//        let pincode = data.address.postcode || "";
//        let address = data.display_name || "";

//        // 🔥 SEND TO BLAZOR
//        if (dotNetHelper) {
//            dotNetHelper.invokeMethodAsync("SetLocationData", {
//                city: city,
//                state: state,
//                pincode: pincode,
//                address: address,
//                lat: lat,
//                lng: lng
//            });
//        }

//    } catch (e) {
//        console.log("Error:", e);
//    }
//}




let dotNetHelper;
let map;
let marker;

window.setDotNetHelper = function (helper) {
    dotNetHelper = helper;
};

// 🔥 INIT SMALL MAP
window.initMap = function () {

    const defaultLocation = {
        lat: 17.6868,
        lng: 83.2185
    };

    map = new google.maps.Map(
        document.getElementById("map"),
        {
            zoom: 15,
            center: defaultLocation,
        }
    );

    marker = new google.maps.Marker({
        position: defaultLocation,
        map: map,
        draggable: true
    });

    // 🔥 CLICK SMALL MAP
    map.addListener("click", function (e) {

        const lat = e.latLng.lat();
        const lng = e.latLng.lng();

        marker.setPosition(e.latLng);

        map.setCenter(e.latLng);

        getAddress(lat, lng);

    });
};


// 🔥 SET LOCATION FROM MAUI
window.setLocationFromDotNet = function (lat, lng) {

    const location = {
        lat: lat,
        lng: lng
    };

    map.setCenter(location);

    marker.setPosition(location);

    getAddress(lat, lng);
};


// 🔥 WEB CURRENT LOCATION
window.getCurrentLocation = function () {

    if (!navigator.geolocation) {

        alert("Geolocation not supported");

        return;
    }

    navigator.geolocation.getCurrentPosition(

        function (position) {

            const lat = position.coords.latitude;
            const lng = position.coords.longitude;

            const location = {
                lat: lat,
                lng: lng
            };

            map.setCenter(location);

            marker.setPosition(location);

            getAddress(lat, lng);

        },

        function (error) {

            alert(error.message);

        }

    );
};


// 🔥 GET ADDRESS
async function getAddress(lat, lng) {

    try {

        const res = await fetch(
            `https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lng}`
        );

        const data = await res.json();

        let city =
            data.address.city ||
            data.address.town ||
            data.address.village ||
            "";

        let state =
            data.address.state || "";

        let pincode =
            data.address.postcode || "";

        let address =
            data.display_name || "";

        if (dotNetHelper) {

            dotNetHelper.invokeMethodAsync(
                "SetLocationData",
                {
                    city: city,
                    state: state,
                    pincode: pincode,
                    address: address,
                    lat: lat,
                    lng: lng
                }
            );
        }

    }
    catch (e) {

        console.log("Error:", e);

    }
}


// 🔥 FULL MAP VARIABLES
let fullMap;
let fullMarker;


// 🔥 OPEN FULL MAP
window.openFullMap = function () {

    const offcanvas =
        new bootstrap.Offcanvas(
            document.getElementById('fullMap')
        );

    offcanvas.show();

    setTimeout(() => {

        const currentPos =
            marker.getPosition();

        fullMap = new google.maps.Map(
            document.getElementById("fullMapCanvas"),
            {
                center: currentPos,
                zoom: 16,
            }
        );

        fullMarker = new google.maps.Marker({
            position: currentPos,
            map: fullMap,
            draggable: true
        });

        // 🔥 CLICK FULL MAP
        fullMap.addListener("click", function (e) {

            fullMarker.setPosition(e.latLng);

        });

        // 🔥 SEARCH AUTOCOMPLETE
        const input =
            document.getElementById("mapSearch");

        const autocomplete =
            new google.maps.places.Autocomplete(input, {
                types: ['geocode']
            });

        google.maps.event.addDomListener(input, 'keydown', function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
            }
        });

        autocomplete.bindTo("bounds", fullMap);

        autocomplete.addListener(
            "place_changed",
            function () {

                const place =
                    autocomplete.getPlace();

                if (!place.geometry ||
                    !place.geometry.location)
                    return;

                fullMap.setCenter(
                    place.geometry.location
                );

                fullMap.setZoom(17);

                fullMarker.setPosition(
                    place.geometry.location
                );

            }
        );

    }, 500);
};


// 🔥 CONFIRM LOCATION
window.confirmLocation = function () {

    const lat =
        fullMarker.getPosition().lat();

    const lng =
        fullMarker.getPosition().lng();

    // 🔥 UPDATE SMALL MAP
    window.setLocationFromDotNet(lat, lng);

    // 🔥 CLOSE FULL MAP
    const el =
        document.getElementById('fullMap');

    const offcanvas =
        bootstrap.Offcanvas.getInstance(el);

    offcanvas.hide();
};


// 🔥 MOVE TO CURRENT LOCATION
window.moveToCurrentLocation = function () {

    if (!navigator.geolocation) {

        alert("Geolocation not supported");

        return;
    }

    navigator.geolocation.getCurrentPosition(

        function (position) {

            const lat =
                position.coords.latitude;

            const lng =
                position.coords.longitude;

            const location = {
                lat: lat,
                lng: lng
            };

            // 🔥 MOVE FULL MAP
            fullMap.setCenter(location);

            // 🔥 MOVE MARKER
            fullMarker.setPosition(location);

            // 🔥 UPDATE ADDRESS
            getAddress(lat, lng);

        },

        function (error) {

            alert(error.message);

        },

        {
            enableHighAccuracy: true,
            timeout: 10000,
            maximumAge: 0
        }

    );
};