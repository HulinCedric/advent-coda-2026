# A Linux server running cron (cronie), whose clock the tests move with libfaketime.
FROM fedora:45
RUN dnf install -y --setopt=install_weak_deps=False cronie libfaketime tzdata && dnf clean all
# The tests start cron themselves, once the clock is set.
CMD ["sleep", "infinity"]