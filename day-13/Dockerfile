# syntax=docker/dockerfile:1

# Node 24 LTS, the workshop's Node, on the official Alpine variant (the lightest official Node image)
ARG NODE_IMAGE=node:24-alpine3.25

# Build: compile the TypeScript and copy the 404 page next to it (dist/)
FROM ${NODE_IMAGE} AS build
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
FROM ${NODE_IMAGE} AS dependencies
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci --omit=dev --ignore-scripts --no-audit --no-fund

# Runtime: the official image as is, with only the compiled rover and its production dependencies
FROM ${NODE_IMAGE} AS runtime
# tini forwards stop signals to node, so the rover stops at once instead of after the 10 s timeout
RUN apk add --no-cache tini
WORKDIR /app
COPY --from=dependencies /app/node_modules ./node_modules
COPY --from=build /app/dist ./dist
ENV NODE_ENV=production \
    PORT=3000
# The official image's unprivileged user: the rover never runs as root
USER node
EXPOSE 3000
ENTRYPOINT ["/sbin/tini", "--"]
# node directly, not npm start: faster start and no npm noise
CMD ["node", "dist/server.js"]