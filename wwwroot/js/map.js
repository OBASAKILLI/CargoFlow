let map;
let markers = [];

function initMap(pickupLat, pickupLng, deliveryLat, deliveryLng) {
    const center = {
        lat: (pickupLat + deliveryLat) / 2,
        lng: (pickupLng + deliveryLng) / 2
    };

    map = new google.maps.Map(document.getElementById("map"), {
        zoom: 12,
        center: center,
        styles: [
            {
                featureType: "poi",
                elementType: "labels",
                stylers: [{ visibility: "off" }]
            }
        ]
    });

    // Clear existing markers
    markers.forEach(marker => marker.setMap(null));
    markers = [];

    // Pickup marker
    const pickupMarker = new google.maps.Marker({
        position: { lat: pickupLat, lng: pickupLng },
        map: map,
        title: "Pickup Location",
        icon: {
            url: "http://maps.google.com/mapfiles/ms/icons/green-dot.png"
        }
    });
    markers.push(pickupMarker);

    // Delivery marker
    const deliveryMarker = new google.maps.Marker({
        position: { lat: deliveryLat, lng: deliveryLng },
        map: map,
        title: "Delivery Location",
        icon: {
            url: "http://maps.google.com/mapfiles/ms/icons/red-dot.png"
        }
    });
    markers.push(deliveryMarker);

    // Draw route
    const directionsService = new google.maps.DirectionsService();
    const directionsRenderer = new google.maps.DirectionsRenderer({
        map: map,
        suppressMarkers: true
    });

    directionsService.route(
        {
            origin: { lat: pickupLat, lng: pickupLng },
            destination: { lat: deliveryLat, lng: deliveryLng },
            travelMode: google.maps.TravelMode.DRIVING
        },
        (response, status) => {
            if (status === "OK") {
                directionsRenderer.setDirections(response);
            }
        }
    );
}

function updateDriverLocation(lat, lng) {
    if (map && markers.length > 2) {
        markers[2].setPosition({ lat: lat, lng: lng });
    } else if (map) {
        const driverMarker = new google.maps.Marker({
            position: { lat: lat, lng: lng },
            map: map,
            title: "Driver Location",
            icon: {
                url: "http://maps.google.com/mapfiles/ms/icons/blue-dot.png"
            }
        });
        markers.push(driverMarker);
    }
}
