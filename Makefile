.PHONY: setup doctor check mock
setup:  ## Create .env, clone product repos into repos/, run doctor
	@./scripts/setup.sh
doctor: ## Check tools and env (no secret values printed)
	@./scripts/doctor.sh
check:  ## Secret scan, JSON validity, markdown links, hook tests
	@./scripts/check.sh
mock:   ## Mock API server from the contract (for mobile/admin work before the API exists)
	@npx -y @stoplight/prism-cli mock contracts/maintenance-reminders.openapi.yaml
