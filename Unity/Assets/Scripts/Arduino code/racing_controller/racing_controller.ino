// ── Pines ──────────────────────────────────────────────
#define PIN_POT_STEER   A0
#define PIN_POT_SPEED   A1
#define PIN_POT_MENU    A2
#define PIN_BTN_TURBO   2
#define PIN_BTN_PAUSE   3

// ── Estado botones (detección de tap) ──────────────────
bool lastTurbo = false;
bool lastPause = false;
bool turboLatch = false;
bool pauseLatch = false;

// ── Envío Serial ───────────────────────────────────────
unsigned long lastSendTime = 0;
const unsigned long SEND_INTERVAL = 20;  // ms

// ── Setup ──────────────────────────────────────────────
void setup() {
  Serial.begin(115200);

  pinMode(PIN_BTN_TURBO, INPUT_PULLUP);
  pinMode(PIN_BTN_PAUSE, INPUT_PULLUP);
}

// ── Loop ───────────────────────────────────────────────
void loop() {
  unsigned long now = millis();

  // — Leer entradas —
  int pot1 = analogRead(PIN_POT_STEER);
  int pot2 = analogRead(PIN_POT_SPEED);
  int pot3 = analogRead(PIN_POT_MENU);

  // INPUT_PULLUP: LOW = presionado, HIGH = suelto
  bool turboNow = digitalRead(PIN_BTN_TURBO) == LOW;
  bool pauseNow = digitalRead(PIN_BTN_PAUSE) == LOW;

  // Latch: si se detecta flanco de subida, queda en true hasta el próximo envío
  if (!lastTurbo && turboNow) turboLatch = true;
  if (!lastPause && pauseNow) pauseLatch = true;

  lastTurbo = turboNow;
  lastPause = pauseNow;

  // — Enviar datos a Unity cada SEND_INTERVAL ms —
  if (now - lastSendTime >= SEND_INTERVAL) {
    lastSendTime = now;
    Serial.print(pot1);               Serial.print(',');
    Serial.print(pot2);               Serial.print(',');
    Serial.print(pot3);               Serial.print(',');
    Serial.print(turboLatch ? 1 : 0); Serial.print(',');
    Serial.println(pauseLatch ? 1 : 0);
    // Reset latches tras envío
    turboLatch = false;
    pauseLatch = false;
  }
}