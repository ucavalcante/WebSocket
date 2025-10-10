#!/usr/bin/env node
/*
  Smoke test para SignalR Hub
  - Usa @microsoft/signalr (instalado no front/)
  - Env vars:
    HUB_URL (ex: https://localhost:5001/hubs/chat)
    TIMEOUT_MS (opcional, padrão 5000)
  Uso:
    node front/scripts/smoke.mjs
*/
import * as signalR from '@microsoft/signalr';

const hubUrl = process.env.HUB_URL || 'http://localhost:5000/hubs/chat';
const timeoutMs = parseInt(process.env.TIMEOUT_MS || '5000', 10);

function wait(ms) {
  return new Promise((r) => setTimeout(r, ms));
}

async function run() {
  console.log(`Smoke: connecting to ${hubUrl}`);
  const connection = new signalR.HubConnectionBuilder()
    .withUrl(hubUrl)
    .withAutomaticReconnect()
    .configureLogging(signalR.LogLevel.Information)
    .build();

  let received = null;

  connection.on('ReceiveMessage', (from, text, timestamp) => {
    console.log('-> Received:', { from, text, timestamp });
    received = { from, text, timestamp };
  });

  try {
    await connection.start();
  } catch (err) {
    console.error('Failed to start connection:', err && err.message ? err.message : err);
    process.exit(2);
  }

  const testText = `smoke-${Date.now()}`;
  console.log('Sending test message:', testText);
  try {
    await connection.invoke('SendMessage', 'smoke-client', testText);
  } catch (err) {
    console.error('Invoke error:', err && err.message ? err.message : err);
    await connection.stop();
    process.exit(3);
  }

  const start = Date.now();
  while (Date.now() - start < timeoutMs && !received) {
    await wait(100);
  }

  await connection.stop();

  if (received && received.text === testText) {
    console.log('SMOKE OK: message roundtrip successful');
    process.exit(0);
  }

  console.error('SMOKE FAIL: did not receive expected message within timeout');
  process.exit(4);
}

run();
