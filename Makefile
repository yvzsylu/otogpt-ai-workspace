.PHONY: setup doctor check mock readiness verify
setup:  ## Create .env, clone product repos into repos/, run doctor
	@./scripts/setup.sh
doctor: ## Check tools and env (no secret values printed)
	@./scripts/doctor.sh
check:  ## Secret scan, JSON validity, markdown links, hook tests
	@./scripts/check.sh
mock:   ## Mock API server from the contract (for mobile/admin work before the API exists)
	@npx -y @stoplight/prism-cli mock contracts/maintenance-reminders.openapi.yaml
readiness: ## Ask a fresh Claude Code session to plan T02 from the repo alone (read-only)
	@claude -p "You just cloned this repo and nobody explained anything. Without editing any files: 1) what is this repo? 2) the 3 most important architecture rules 3) the plan for task T02 of maintenance reminders (files, tests first, ACs) 4) is T02 behind a human gate? Under 250 words." --allowedTools "Read,Grep,Glob"
verify: ## Check the repo against every requirement of the challenge brief
	@python3 scripts/verify-brief.py
