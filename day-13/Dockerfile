# syntax=docker/dockerfile:1

# Node 24 LTS: the workshop's Node, and once stripped the lightest supported LTS binary
ARG NODE_VERSION=24
ARG ALPINE_VERSION=3.25

# Runtime files: the stripped node binary, the only libraries it links (musl, libstdc++, libgcc) and tini
FROM node:${NODE_VERSION}-alpine${ALPINE_VERSION} AS node
RUN apk add --no-cache binutils tini-static \
    && mkdir -p /rootfs/usr/local/bin /rootfs/sbin \
    && strip --strip-all -o /rootfs/usr/local/bin/node /usr/local/bin/node \
    && cp /sbin/tini-static /rootfs/sbin/tini \
    && for library in $(ldd /usr/local/bin/node | awk '/=>/ { print $3; next } /ld-musl/ { print $1 }' | sort -u); do \
         mkdir -p "/rootfs$(dirname "$library")" && cp -L "$library" "/rootfs$library"; \
       done

# Build: compile the TypeScript and copy the 404 page next to it (dist/)
FROM node:${NODE_VERSION}-alpine${ALPINE_VERSION} AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY tsconfig.json ./
COPY src ./src
RUN npm run build

# Tests, on demand only: docker build --target test .
FROM build AS test
COPY jest.config.cjs ./
COPY tests ./tests
RUN npm test

# Production dependencies only: express, without TypeScript, Jest or tsx
FROM node:${NODE_VERSION}-alpine${ALPINE_VERSION} AS dependencies
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci --omit=dev --ignore-scripts --no-audit --no-fund

# Runtime: nothing but node, its libraries, tini and the rover.
# No shell, no package manager, no npm: nothing for the Mind Flayer to observe.
FROM scratch AS runtime
COPY --from=node /rootfs /
WORKDIR /app
COPY --from=dependencies /app/node_modules ./node_modules
COPY --from=build /app/dist ./dist
ENV NODE_ENV=production \
    PORT=3000
# nobody: the rover never runs as root
USER 65534:65534
EXPOSE 3000
# tini forwards stop signals to node, so the rover stops at once instead of after the 10 s timeout
ENTRYPOINT ["/sbin/tini", "--"]
CMD ["/usr/local/bin/node", "dist/server.js"]