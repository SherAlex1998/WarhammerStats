FROM node:24-alpine AS build
WORKDIR /source
COPY src/WarhammerStats.Web/package.json src/WarhammerStats.Web/package-lock.json ./
RUN npm ci
COPY src/WarhammerStats.Web .
RUN npm run build

FROM caddy:2-alpine
COPY src/WarhammerStats.Web/Caddyfile /etc/caddy/Caddyfile
# A mistake in the settings stops the deploy here, while the old site still works.
RUN caddy validate --adapter caddyfile --config /etc/caddy/Caddyfile
COPY --from=build /source/dist /srv
