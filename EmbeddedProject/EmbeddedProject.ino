#include <WiFi.h>
#include <WiFiClient.h>
#include <WebServer.h>
#include <DHT.h>

/* ESP32 Access Point Settings */
const char* ssid = "Wifi";
const char* password = "12345678";

/* Web Server */
WebServer server(80);

/* DHT11 Setup */
#define DHTPIN 26
#define DHTTYPE DHT11

DHT dht(DHTPIN, DHTTYPE);

/* Webpage Function */
void handleRoot() {

  float temperature = dht.readTemperature();
  float humidity = dht.readHumidity();

  /* Check sensor */
  if (isnan(temperature) || isnan(humidity)) {

    server.send(200, "text/html",
                "<h1>DHT Sensor Error</h1>");

    return;
  }

  String html = "";

  html += "<!DOCTYPE html>";
  html += "<html>";

  html += "<head>";
  html += "<meta http-equiv='refresh' content='4'>";
  html += "<meta name='viewport' content='width=device-width, initial-scale=1.0'>";
  html += "<title>ESP32 Weather Station</title>";

  html += "<style>";

  html += "body{";
  html += "margin:0;";
  html += "font-family:Arial,sans-serif;";
  html += "background:linear-gradient(to right,#1e3c72,#2a5298);";
  html += "color:white;";
  html += "text-align:center;";
  html += "}";

  html += ".container{";
  html += "margin-top:80px;";
  html += "}";

  html += ".card{";
  html += "background:rgba(255,255,255,0.2);";
  html += "width:320px;";
  html += "margin:auto;";
  html += "padding:20px;";
  html += "border-radius:15px;";
  html += "box-shadow:0 4px 10px rgba(0,0,0,0.3);";
  html += "}";

  html += "h1{font-size:32px;}";
  html += "p{font-size:24px;}";

  html += "</style>";
  html += "</head>";

  html += "<body>";

  html += "<div class='container'>";
  html += "<h1>ESP32 Weather Station</h1>";

  html += "<div class='card'>";

  html += "<p> Temperature: ";
  html += String(temperature, 1);
  html += " °C</p>";

  html += "<p> Humidity: ";
  html += String(humidity, 1);
  html += " %</p>";

  html += "</div>";

  html += "<p>Updates every 4 seconds</p>";
  html += "<p>Connect to Wi-Fi: <b>Wifi</b></p>";

  html += "</div>";

  html += "</body>";
  html += "</html>";

  server.send(200, "text/html", html);
}

void setup() {

  Serial.begin(115200);

  dht.begin();

  Serial.println();
  Serial.println("Starting ESP32 Access Point...");

  /* Create Wi-Fi Hotspot */
  WiFi.softAP(ssid, password);

  IPAddress IP = WiFi.softAPIP();

  Serial.println("Access Point Started!");
  Serial.print("SSID: ");
  Serial.println(ssid);

  Serial.print("Password: ");
  Serial.println(password);

  Serial.print("AP IP Address: ");
  Serial.println(IP);

  server.on("/", handleRoot);

  server.begin();

  Serial.println("HTTP Server Started");
}

void loop() {

  server.handleClient();

}