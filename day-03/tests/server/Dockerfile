# A Linux server running cron (cronie), whose clock the tests move with libfaketime.
FROM fedora:45
RUN dnf install -y --setopt=install_weak_deps=False cronie libfaketime tzdata && dnf clean all
CMD ["sh", "-c", "crontab /tmp/backup.cron && exec crond -n"]