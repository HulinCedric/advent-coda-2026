FROM debian:bookworm-slim

RUN apt-get update \
    && apt-get install -y --no-install-recommends gnucobol3 \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY hello-world.cob .
RUN cobc -x hello-world.cob

CMD ["./hello-world"]