# docker build -t johalab . && docker run -d --name johalab -p 47100:47100 -v johalab:/data --restart=always johalab
FROM debian:bookworm-slim
RUN useradd --system --uid 990 johalab && mkdir -p /data && chown johalab /data
COPY dastur /opt/johalab
USER johalab
VOLUME /data
EXPOSE 47100
ENTRYPOINT ["/opt/johalab/JohaLAB.Server","--console","--data=/data"]
