#!/usr/bin/env bash
# JohaLAB serverini Linux'ga (bulut yoki lokal) o'rnatadi yoki yangilaydi. Ma'lumotga tegmaydi.
#   sudo ./ornat.sh [--port=47100] [--ruxsat="203.0.113.5,10.0.0.0/8"]
set -euo pipefail
PORT=47100; RUXSAT=""; for a in "$@"; do case "$a" in --port=*) PORT="${a#*=}";; --ruxsat=*) RUXSAT="${a#*=}";; *) echo "Noma'lum: $a"; exit 1;; esac; done
[ "$(id -u)" = 0 ] || { echo "Administrator huquqi kerak: sudo ./ornat.sh"; exit 1; }
D="$(cd "$(dirname "$0")" && pwd)"; APP=/opt/johalab; DATA=/var/lib/johalab; SD=0; [ -d /run/systemd/system ] && SD=1
id johalab >/dev/null 2>&1 || useradd --system --home "$DATA" --shell /usr/sbin/nologin johalab
[ $SD = 1 ] && systemctl stop johalab 2>/dev/null || true
mkdir -p "$APP" "$DATA"; rm -rf "$APP.yangi"; cp -r "$D/dastur" "$APP.yangi"; rm -rf "$APP.eski"; mv "$APP" "$APP.eski"; mv "$APP.yangi" "$APP"; rm -rf "$APP.eski"
chmod 755 "$APP/JohaLAB.Server"; chown -R root:root "$APP"; chown -R johalab:johalab "$DATA"; chmod 700 "$DATA"; echo "$PORT" > "$DATA/port.txt"; chown johalab:johalab "$DATA/port.txt"
mkdir -p /etc/systemd/system; cat > /etc/systemd/system/johalab.service <<S
[Unit]
Description=JohaLAB Server
After=network-online.target
Wants=network-online.target
[Service]
User=johalab
ExecStart=$APP/JohaLAB.Server --console --data=$DATA
Restart=always
RestartSec=5
NoNewPrivileges=yes
ProtectSystem=strict
ProtectHome=yes
PrivateTmp=yes
ReadWritePaths=$DATA
LimitNOFILE=65536
[Install]
WantedBy=multi-user.target
S
if command -v ufw >/dev/null && ufw status 2>/dev/null | grep -q "Status: active"; then if [ -n "$RUXSAT" ]; then IFS=','; for ip in $RUXSAT; do ufw allow from "$ip" to any port "$PORT" proto tcp; done; unset IFS; else ufw allow "$PORT/tcp"; fi; fi
if [ $SD = 1 ]; then systemctl daemon-reload; systemctl enable --now johalab; sleep 4; systemctl --no-pager --lines=4 status johalab || true; else echo "systemd topilmadi. Qo'lda ishga tushirish: sudo -u johalab $APP/JohaLAB.Server --console --data=$DATA"; fi
echo; echo "Tayyor. Port $PORT, ma'lumot $DATA. Birinchi kirish: admin / admin (parol darhol almashtiriladi)."; [ -z "$RUXSAT" ] && echo "DIQQAT: port hammaga ochiq. Sozlamalar > Xavfsizlik oynasida ruxsat etilgan manzillarni yozing yoki VPN ishlating." || true
