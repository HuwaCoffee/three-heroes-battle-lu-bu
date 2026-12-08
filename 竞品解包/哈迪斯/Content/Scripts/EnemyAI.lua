AIThreadName = "AIThread"

function AggressiveAI( enemy, currentRun )

	local attackDistance = 250
	local bufferDistance = 50

	while IsAIActive( enemy, currentRun ) do

		-- Move to player
		Move({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId, Mode = "Precise" })

		-- Wait until within attack range
		enemy.AINotifyName = "WithinDistance"..enemy.ObjectId

		NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId, Distance = attackDistance, Notify = enemy.AINotifyName, Timeout = 5.0 })
		waitUntil( enemy.AINotifyName )

		-- Prepare to attack
		Stop({ Id = enemy.ObjectId })
		AngleTowardTarget({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId })
		wait( 0.5, enemy.AIThreadName )

		local distanceToPlayer = GetDistance({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId })
		if distanceToPlayer < attackDistance + bufferDistance then
			-- Player still in range, fire weapon
			FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId })
			-- Post-attack recover window
			wait( 1.0, enemy.AIThreadName )
		else
			-- Player moved out of range while preparing to attack, start over
		end

	end

end

function TrainingAI( enemy, currentRun )
	--[[if enemy.AITetherToSpawnLocation then
		enemy.TetherId = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = enemy.ObjectId })
	end

	while IsAlive({ Id = enemy.ObjectId }) do
		if enemy.TetherId ~= nil then
			local distance = GetDistance({ Id = enemy.ObjectId, DestinationId = enemy.TetherId })
			local tetherDistance = enemy.AITetherDistance or 500
			if distance > tetherDistance then
				Move({ Id = enemy.ObjectId, DestinationId = enemy.TetherId, Mode = "Default" })
			end
		end
		waitGameplayTime( 1, enemy.AIThreadName )
	end]]--
end

function AttackOnlyGroups( enemy, currentRun )
	if enemy.IdleAnimation ~= nil then
		SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
	end

	while IsAIActive( enemy, currentRun ) do
		-- Wait for target to come within range, no timeout
		enemy.AINotifyName = "WithinDistance"..enemy.ObjectId

		NotifyWithinDistanceAny({ Id = enemy.ObjectId, DestinationNames = enemy.TargetGroups, Distance = enemy.AIAttackDistance, ScaleY = 0.5, Notify = enemy.AINotifyName, UseLocationZ = true })
		waitUntil( enemy.AINotifyName )
		local nearbyTargetId = NotifyResultsTable[enemy.AINotifyName]

		-- If disabled while waiting
		if not IsAIActive( enemy, currentRun ) then
			SetAnimation({ DestinationId = enemy.ObjectId, Name = enemy.DisabledAnimation })
			break
		end

		-- Prepare to attack
		if enemy.PreAttackAnimation ~= nil then
			SetAnimation({ Name = enemy.PreAttackAnimation, DestinationId = enemy.ObjectId })
		end
		if enemy.AttackWarningAnimation ~= nil then
			CreateAnimation({ Name = enemy.AttackWarningAnimation, DestinationId = enemy.ObjectId, ScaleRadius = enemy.AttackWarningAnimationRadius })
		end
		Shake({ Id = enemy.ObjectId, Speed = 350, Distance = 2, Duration = enemy.PreAttackDuration })
		if enemy.PreAttackColor ~= nil then
			SetColor({ Color = enemy.PreAttackColor, Id = enemy.ObjectId, Duration = enemy.PreAttackDuration / 3 })
		end
		if enemy.PreAttackSound ~= nil then
			PlaySound({ Name = enemy.PreAttackSound, Id = enemy.ObjectId })
		end
		wait( enemy.PreAttackDuration, enemy.AIThreadName )

		if enemy.AttackWarningAnimation ~= nil then
			StopAnimation({ Name = enemy.AttackWarningAnimation, DestinationId = enemy.ObjectId })
		end

		-- Attack
		FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = enemy.ObjectId, DestinationId = nearbyTargetId })

		-- Post-attack recover window
		if enemy.PreAttackColor ~= nil then
			Flash({ Id = enemy.ObjectId, Speed = 2, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, Duration = enemy.PostAttackCooldown })
		end
		if enemy.ReloadingLoopSound ~= nil then
			enemy.ReloadSoundId = PlaySound({ Name = enemy.ReloadingLoopSound, Id = enemy.ObjectId })
		end
		if enemy.PostAttackAnimation ~= nil then
			SetAnimation({ Name = enemy.PostAttackAnimation, DestinationId = enemy.ObjectId })
		end
		wait( enemy.PostAttackCooldown, enemy.AIThreadName )
		SetColor({ Color = enemy.White, Id = enemy.ObjectId })
		StopSound({ Id = enemy.ReloadSoundId, Duration = 0.2 })

		if enemy.AIResetDistance ~= nil then
			-- Wait until target leaves before resetting
			enemy.AINotifyName = "OutsideDistance"..enemy.ObjectId

			NotifyOutsideDistance({ Id = enemy.ObjectId, DestinationId = nearbyTargetId, Distance = enemy.AIResetDistance, Notify = enemy.AINotifyName })
			waitUntil( enemy.AINotifyName )

			if not IsAIActive( enemy, currentRun ) then
				break
			end

			if enemy.IdleAnimation ~= nil then
				SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
			end
			if enemy.ReloadedSound ~= nil then
				PlaySound({ Name = enemy.ReloadedSound, Id = enemy.ObjectId })
			end
		end
	end

end

function FireAndQuit( enemy, currentRun )
	FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = enemy.ObjectId })
end

function GroupCollisionRetaliate( enemies, currentRun )

	wait( 0.1, RoomThreadName )

	while not IsEmpty( enemies ) do

		local enemy = enemies[1]
		local enemyIds = {}
		for k, enemy in pairs( enemies ) do
			table.insert( enemyIds, enemy.ObjectId )
		end
		local aiData = enemy.DefaultAIData or enemy

		-- Wait for player to come within range, no timeout
		enemy.AINotifyName = "CollisionWith"..enemy.ObjectId

		NotifyOnCollide({ Ids = enemyIds, DestinationNames = enemy.TargetGroups, PointOnly = aiData.PointOnlyCollision, Notify = enemy.AINotifyName })
		waitUntil( enemy.AINotifyName )
		local colliderId = NotifyResultsTable[enemy.AINotifyName]

		local velocity = GetVelocity({ Id = colliderId })
		if enemy.RequiredVictimVelocity ~= nil and velocity < enemy.RequiredVictimVelocity then
			wait( 0.1, enemy.AIThreadName )
		else
			-- Prepare to attack
			if enemy.PreAttackAnimation ~= nil then
				SetAnimation({ Name = enemy.PreAttackAnimation, DestinationId = enemy.ObjectId })
			end
			if enemy.AttackWarningAnimation ~= nil then
				CreateAnimation({ Name = enemy.AttackWarningAnimation, DestinationId = enemy.ObjectId, ScaleRadius = enemy.AttackWarningAnimationRadius })
			end
			Shake({ Id = enemy.ObjectId, Speed = 350, Distance = 2, Duration = enemy.PreAttackDuration })
			if enemy.PreAttackColor ~= nil then
				SetColor({ Color = enemy.PreAttackColor, Id = enemy.ObjectId, Duration = enemy.PreAttackDuration / 3 })
			end
			if enemy.PreAttackSound ~= nil then
				PlaySound({ Name = enemy.PreAttackSound, Id = enemy.ObjectId })
			end
			wait( enemy.PreAttackDuration, enemy.AIThreadName )

			if enemy.AttackWarningAnimation ~= nil then
				StopAnimation({ Name = enemy.AttackWarningAnimation, DestinationId = enemy.ObjectId })
			end

			-- Attack
			FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = enemy.ObjectId, DestinationId = colliderId })

			-- Post-attack recover window
			if enemy.PreAttackColor ~= nil then
				Flash({ Id = enemy.ObjectId, Speed = 2, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, Duration = enemy.PostAttackCooldown })
			end
			if enemy.ReloadingLoopSound ~= nil then
				enemy.ReloadSoundId = PlaySound({ Name = enemy.ReloadingLoopSound, Id = enemy.ObjectId })
			end
			if enemy.PostAttackAnimation ~= nil then
				SetAnimation({ Name = enemy.PostAttackAnimation, DestinationId = enemy.ObjectId })
			end
			wait( enemy.PostAttackCooldown, enemy.AIThreadName )
			SetColor({ Color = enemy.White, Id = enemy.ObjectId })
			StopSound({ Id = enemy.ReloadSoundId, Duration = 0.2 })

			if enemy.AIResetDistance ~= nil then
				DebugPrint({ Text = "WAIT" })
				-- Wait until target leaves before resetting
				enemy.AINotifyName = "OutsideDistance"..enemy.ObjectId

				NotifyOutsideDistance({ Id = enemy.ObjectId, DestinationId = nearbyTargetId, Distance = enemy.AIResetDistance, Notify = enemy.AINotifyName })
				waitUntil( enemy.AINotifyName )

				if enemy.IdleAnimation ~= nil then
					SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
				end
				if enemy.ReloadedSound ~= nil then
					PlaySound({ Name = enemy.ReloadedSound, Id = enemy.ObjectId })
				end
			end
		end

	end


end

function CollisionRetaliate( enemy, currentRun )
	if enemy.IdleAnimation ~= nil then
		SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
	end

	local aiData = enemy.DefaultAIData or enemy

	while IsAIActive( enemy, currentRun ) do

		-- Wait for player to come within range, no timeout
		enemy.AINotifyName = "CollisionWith"..enemy.ObjectId

		NotifyOnCollide({ Id = enemy.ObjectId, DestinationNames = enemy.TargetGroups, PointOnly = aiData.PointOnlyCollision, Notify = enemy.AINotifyName })
		waitUntil( enemy.AINotifyName )
		local colliderId = NotifyResultsTable[enemy.AINotifyName]
		DebugPrint({ Text = colliderId })

		local velocity = GetVelocity({ Id = colliderId })
		if enemy.RequiredVictimVelocity ~= nil and velocity < enemy.RequiredVictimVelocity then
			wait( 0.1, enemy.AIThreadName )
		else
			-- If disabled while waiting
			if not IsAIActive( enemy, currentRun ) then
				if enemy.DisabledAnimation ~= nil then
					SetAnimation({ DestinationId = enemy.ObjectId, Name = enemy.DisabledAnimation })
				end
				return
			end

			-- Prepare to attack
			if enemy.PreAttackAnimation ~= nil then
				SetAnimation({ Name = enemy.PreAttackAnimation, DestinationId = enemy.ObjectId })
			end
			if enemy.AttackWarningAnimation ~= nil then
				CreateAnimation({ Name = enemy.AttackWarningAnimation, DestinationId = enemy.ObjectId, ScaleRadius = enemy.AttackWarningAnimationRadius })
			end
			Shake({ Id = enemy.ObjectId, Speed = 350, Distance = 2, Duration = enemy.PreAttackDuration })
			if enemy.PreAttackColor ~= nil then
				SetColor({ Color = enemy.PreAttackColor, Id = enemy.ObjectId, Duration = enemy.PreAttackDuration / 3 })
			end
			if enemy.PreAttackSound ~= nil then
				PlaySound({ Name = enemy.PreAttackSound, Id = enemy.ObjectId })
			end
			wait( enemy.PreAttackDuration, enemy.AIThreadName )

			if enemy.AttackWarningAnimation ~= nil then
				StopAnimation({ Name = enemy.AttackWarningAnimation, DestinationId = enemy.ObjectId })
			end

			-- Attack
			FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = enemy.ObjectId, DestinationId = colliderId })

			-- Post-attack recover window
			if enemy.PreAttackColor ~= nil then
				Flash({ Id = enemy.ObjectId, Speed = 2, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, Duration = enemy.PostAttackCooldown })
			end
			if enemy.ReloadingLoopSound ~= nil then
				enemy.ReloadSoundId = PlaySound({ Name = enemy.ReloadingLoopSound, Id = enemy.ObjectId })
			end
			if enemy.PostAttackAnimation ~= nil then
				SetAnimation({ Name = enemy.PostAttackAnimation, DestinationId = enemy.ObjectId })
			end
			wait( enemy.PostAttackCooldown, enemy.AIThreadName )
			SetColor({ Color = enemy.White, Id = enemy.ObjectId })
			StopSound({ Id = enemy.ReloadSoundId, Duration = 0.2 })

			if enemy.AIResetDistance ~= nil then
				DebugPrint({ Text = "WAIT" })
				-- Wait until target leaves before resetting
				enemy.AINotifyName = "OutsideDistance"..enemy.ObjectId

				NotifyOutsideDistance({ Id = enemy.ObjectId, DestinationId = nearbyTargetId, Distance = enemy.AIResetDistance, Notify = enemy.AINotifyName })
				waitUntil( enemy.AINotifyName )

				if not IsAIActive( enemy, currentRun ) then
					break
				end

				if enemy.IdleAnimation ~= nil then
					SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
				end
				if enemy.ReloadedSound ~= nil then
					PlaySound({ Name = enemy.ReloadedSound, Id = enemy.ObjectId })
				end
			end
		end

	end


end

function SeekingCollisionRetaliate( enemy, currentRun )

	local attackDistance = 110

	while IsAIActive( enemy, currentRun ) do

		-- Move to player
		Move({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId, Mode = "Precise" })

		-- Wait until within attack range
		enemy.AINotifyName = "WithinDistance"..enemy.ObjectId

		NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId, Distance = attackDistance, Notify = enemy.AINotifyName, Timeout = enemy.AIMoveWithinRangeTimeout or 5.0 })
		waitUntil( enemy.AINotifyName )

		-- Prepare to attack
		Stop({ Id = enemy.ObjectId })

		if enemy.PreAttackAnimation ~= nil then
			SetAnimation({ Name = enemy.PreAttackAnimation, DestinationId = enemy.ObjectId })
		end
		Shake({ Id = enemy.ObjectId, Speed = 350, Distance = 2, Duration = enemy.PreAttackDuration })
		if enemy.PreAttackColor ~= nil then
			SetColor({ Color = enemy.PreAttackColor, Id = enemy.ObjectId, Duration = enemy.PreAttackDuration / 3 })
		end
		if enemy.PreAttackSound ~= nil then
			PlaySound({ Name = enemy.PreAttackSound, Id = enemy.ObjectId })
		end
		wait( enemy.PreAttackDuration, enemy.AIThreadName )

		-- Attack
		FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId })

		-- Post-attack recover window
		if enemy.PreAttackColor ~= nil then
			SetColor({ Color = enemy.White, Id = enemy.ObjectId, Duration = enemy.PostAttackCooldown })
		end
		if enemy.ReloadingLoopSound ~= nil then
			enemy.ReloadSoundId = PlaySound({ Name = enemy.ReloadingLoopSound, Id = enemy.ObjectId })
		end
		wait( enemy.PostAttackCooldown, enemy.AIThreadName )
		StopSound({ Id = enemy.ReloadSoundId, Duration = 0.2 })
		if enemy.ReloadedSound ~= nil then
			PlaySound({ Name = enemy.ReloadedSound, Id = enemy.ObjectId })
		end

	end

end

function PassiveAttack( enemy, currentRun )
	SetAnimation({ Name = enemy.PreAttackAnimation, DestinationId = enemy.ObjectId })
	if enemy.WakeUpDelay ~= nil or (enemy.WakeUpDelayMin ~= nil and enemy.WakeUpDelayMax ~= nil) then
		local wakeUpDelay = enemy.WakeUpDelay or RandomFloat(enemy.WakeUpDelayMin, enemy.WakeUpDelayMax)
		wait(wakeUpDelay, enemy.AIThreadName)
	end

	while IsAIActive( enemy, currentRun ) do
		if enemy.AIResetDistance ~= nil then
			-- Check if target within range
			enemy.AINotifyName = "WithinDistance"..enemy.ObjectId

			NotifyWithinDistanceAny({ Id = enemy.ObjectId, DestinationNames = enemy.TargetGroups, Distance = enemy.AIAttackDistance, ScaleY = 0.5, Notify = enemy.AINotifyName, Timeout = 0.1 })
			waitUntil( enemy.AINotifyName )
			local nearbyTargetId = NotifyResultsTable[enemy.AINotifyName]

			if nearbyTargetId ~= nil then
				-- Wait until target leaves before resetting
				enemy.AINotifyName = "OutsideDistance"..enemy.ObjectId

				NotifyOutsideDistance({ Id = enemy.ObjectId, DestinationId = nearbyTargetId, Distance = enemy.AIResetDistance, Notify = enemy.AINotifyName })
				waitUntil( enemy.AINotifyName )
				if enemy.IdleAnimation ~= nil then
					SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
				end
				if enemy.ReloadedSound ~= nil then
					PlaySound({ Name = enemy.ReloadedSound, Id = enemy.ObjectId })
				end
			end
		end

		-- check for brain enemy; disable this if it's destroyed
		local brainEnemyId = nil
		if enemy.BrainEnemy ~= nil then
			brainEnemyId = GetClosestUnitOfType({ Id = enemy.ObjectId, DestinationName = enemy.BrainEnemy, Distance = 1200 })
		end
		if brainEnemyId ~= nil and not IsAlive({ Id = brainEnemyId }) then
			return
		end

		-- Prepare to attack
		if enemy.PreAttackAnimation ~= nil then
			SetAnimation({ Name = enemy.PreAttackAnimation, DestinationId = enemy.ObjectId })
		end
		if enemy.AttackWarningAnimation ~= nil then
			CreateAnimation({ Name = enemy.AttackWarningAnimation, DestinationId = enemy.ObjectId, ScaleRadius = enemy.AttackWarningAnimationRadius })
		end
		if enemy.PreAttackSound ~= nil then
			PlaySound({ Name = enemy.PreAttackSound, Id = enemy.ObjectId })
		end
		Shake({ Id = enemy.ObjectId, Speed = 350, Distance = 2, Duration = enemy.PreAttackDuration })
		local originalColor = enemy.Color
		if enemy.PreAttackColor ~= nil then
			SetColor({ Color = enemy.PreAttackColor, Id = enemy.ObjectId, Duration = enemy.PreAttackDuration })
		end
		wait( enemy.PreAttackDuration, enemy.AIThreadName )

		local targetId = nil
		if enemy.TargetSelf then
			targetId = enemy.ObjectId
		end

		if enemy.AttackWarningAnimation ~= nil then
			StopAnimation({ Name = enemy.AttackWarningAnimation, DestinationId = enemy.ObjectId })
		end

		if not enemy.DisableAIWhenReady then

			-- Attack
			FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = enemy.ObjectId, DestinationId = targetId })

			-- Post-attack recover window
			if enemy.PreAttackColor ~= nil then
				SetColor({ Color = originalColor, Id = enemy.ObjectId, Duration = enemy.PostAttackCooldown })
			end
			if enemy.PostAttackFlash then
				Flash({ Id = enemy.ObjectId, Speed = 2, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, Duration = enemy.PostAttackCooldown })
			end
			if enemy.PostAttackAnimation ~= nil then
				SetAnimation({ Name = enemy.PostAttackAnimation, DestinationId = enemy.ObjectId })
			end
			if enemy.ReloadingLoopSound ~= nil then
				enemy.ReloadSoundId = PlaySound({ Name = enemy.ReloadingLoopSound, Id = enemy.ObjectId })
			end

			local postAttackCooldown = enemy.PostAttackCooldown
			if enemy.PostAttackCooldown == nil and enemy.PostAttackCooldownMin ~= nil and enemy.PostAttackCooldownMax ~= nil then
				postAttackCooldown = RandomFloat(enemy.PostAttackCooldownMin, enemy.PostAttackCooldownMax)
			end
			wait( postAttackCooldown, enemy.AIThreadName )

			StopSound({ Id = enemy.ReloadSoundId, Duration = 0.2 })
			if enemy.ReloadedSound ~= nil then
				PlaySound({ Name = enemy.ReloadedSound, Id = enemy.ObjectId })
			end

		end
	end

end

function RemoteAttack( enemy, currentRun )
	if enemy.IdleAnimation ~= nil then
		SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
	end

	while IsAIActive( enemy, currentRun ) do

		-- Wait for target to come within range, no timeout
		enemy.AINotifyName = "WithinDistance"..enemy.ObjectId

		NotifyWithinDistanceAny({ Id = enemy.ObjectId, DestinationNames = enemy.TargetGroups, Distance = enemy.AIAttackDistance, ScaleY = 0.5, Notify = enemy.AINotifyName })
		waitUntil( enemy.AINotifyName )
		local nearbyTargetId = NotifyResultsTable[enemy.AINotifyName]

		-- If disabled while waiting
		if not IsAIActive( enemy, currentRun ) then
			SetAnimation({ DestinationId = enemy.ObjectId, Name = enemy.DisabledAnimation })
			return
		end

		local linkedEnemyId = nil
		local linkedEnemyData = EnemyData[enemy.LinkedEnemy]
		if enemy.LinkedEnemy ~= nil then
			linkedEnemyId = GetClosestUnitOfType({ Id = enemy.ObjectId, DestinationName = enemy.LinkedEnemy, Distance = 2000 })
		end
		AngleTowardTarget({ Id = linkedEnemyId, DestinationId = enemy.ObjectId })

		-- Prepare to attack
		if enemy.PreAttackAnimation ~= nil then
			SetAnimation({ Name = enemy.PreAttackAnimation, DestinationId = enemy.ObjectId })
		end
		if linkedEnemyData.PreAttackAnimation ~= nil then
			SetAnimation({ Name = linkedEnemyData.PreAttackAnimation, DestinationId = linkedEnemyId })
		end

		if enemy.PreAttackColor ~= nil then
			SetColor({ Color = enemy.PreAttackColor, Id = enemy.ObjectId, Duration = enemy.PreAttackDuration / 3 })
		end
		if enemy.PreAttackSound ~= nil then
			PlaySound({ Name = enemy.PreAttackSound, Id = enemy.ObjectId })
		end
		if enemy.AIAimLine and enemy.AIAimLineDuringCharge then
			CreateAimLine( enemy, enemy, linkedEnemyId )
		end
		wait( enemy.PreAttackDuration, enemy.AIThreadName )

		CleanupAimLines( enemy )

		-- Attack
		local fireTicks = 1
		if enemy.AIFireTicksMin ~= nil and enemy.AIFireTicksMax ~= nil then
			fireTicks = RandomInt( enemy.AIFireTicksMin, enemy.AIFireTicksMax )
		end
		for fireTick = 1, fireTicks, 1 do
			FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = linkedEnemyId, DestinationId = enemy.ObjectId })
			wait( enemy.AIFireTicksCooldown, enemy.AIThreadName )
		end

		if not IsAIActive( enemy, currentRun ) then
			break
		end

		-- Post-attack recover window
		if enemy.PreAttackColor ~= nil then
			SetColor({ Color = enemy.PreAttackColor, Id = enemy.ObjectId })
			SetColor({ Color = enemy.White, Id = enemy.ObjectId, Duration = enemy.PostAttackCooldown })
		end
		if enemy.PostAttackAnimation ~= nil then
			SetAnimation({ Name = enemy.PostAttackAnimation, DestinationId = enemy.ObjectId })
		end
		if linkedEnemyData.PostAttackAnimation ~= nil then
			SetAnimation({ Name = linkedEnemyData.PostAttackAnimation, DestinationId = linkedEnemyId })
		end
		if enemy.ReloadingLoopSound ~= nil then
			enemy.ReloadSoundId = PlaySound({ Name = enemy.ReloadingLoopSound, Id = enemy.ObjectId })
		end
		wait( enemy.PostAttackCooldown, enemy.AIThreadName )
		StopSound({ Id = enemy.ReloadSoundId, Duration = 0.2 })

		if enemy.AIResetDistance ~= nil then
			-- Wait until target leaves before resetting
			enemy.AINotifyName = "OutsideDistance"..enemy.ObjectId

			NotifyOutsideDistance({ Id = enemy.ObjectId, DestinationId = nearbyTargetId, Distance = enemy.AIResetDistance, Notify = enemy.AINotifyName })
			waitUntil( enemy.AINotifyName )

			if not IsAIActive( enemy, currentRun ) then
				break
			end

			if enemy.IdleAnimation ~= nil then
				SetAnimation({ Name = enemy.IdleAnimation, DestinationId = enemy.ObjectId })
			end
			if enemy.ReloadedSound ~= nil then
				PlaySound({ Name = enemy.ReloadedSound, Id = enemy.ObjectId })
			end
		end

	end

end

function RemoteAttackPassive( enemy, currentRun )

	while IsAIActive( enemy, currentRun ) do

		-- check for brain enemy; disable this if it's destroyed
		local brainEnemyId = nil
		if enemy.BrainEnemy ~= nil then
			brainEnemyId = GetClosestUnitOfType({ Id = enemy.ObjectId, DestinationName = enemy.BrainEnemy, Distance = 1200 })
		end
		if brainEnemyId ~= nil and not IsAlive({ Id = brainEnemyId }) then
			return
		end

		-- find closest linked emitter, angle it toward this
		local linkedEnemyId = nil
		if enemy.LinkedEnemy ~= nil then
			linkedEnemyId = GetClosestUnitOfType({ Id = enemy.ObjectId, DestinationName = enemy.LinkedEnemy, Distance = 500 })
		end
		AngleTowardTarget({ Id = linkedEnemyId, DestinationId = enemy.ObjectId })

		wait( enemy.PreAttackDuration, enemy.AIThreadName )

		-- Attack
		for clipShot = 1, enemy.ClipSize, 1 do
			FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = linkedEnemyId, DestinationId = enemy.ObjectId })
			wait( enemy.Cooldown, enemy.AIThreadName )
		end

		-- Post-attack recover window
		if enemy.PreAttackColor ~= nil then
			Flash({ Id = enemy.ObjectId, Speed = 2, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, Duration = enemy.PostAttackCooldown })
		end
		if enemy.ReloadingLoopSound ~= nil then
			enemy.ReloadSoundId = PlaySound({ Name = enemy.ReloadingLoopSound, Id = enemy.ObjectId })
		end
		wait( enemy.PostAttackCooldown, enemy.AIThreadName )
		SetColor({ Color = enemy.White, Id = enemy.ObjectId })
		StopSound({ Id = enemy.ReloadSoundId, Duration = 0.2 })
		if enemy.ReloadedSound ~= nil then
			PlaySound({ Name = enemy.ReloadedSound, Id = enemy.ObjectId })
		end

	end

end

function FriendAI( friendId, currentRun )

	local attackDistance = 300
	local bufferDistance = 100

	while IsAIActive( enemy, currentRun ) do

		-- Move to an enemy unit near to the player
		local nearbyEnemyUnit = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationName = "GroundEnemies", Distance = 1300 })
		if nearbyEnemyUnit == 0 then
			nearbyEnemyUnit = GetClosest({ Id = currentRun.Hero.ObjectId, DestinationName = "FlyingEnemies", Distance = 1300 })
		end
		if nearbyEnemyUnit > 0 then
			MoveWithinRange(enemy, nearbyEnemyUnit)
		else
			wait( 1.0, enemy.AIThreadName )
		end

		-- Prepare to attack
		Stop({ Id = friendId})
		AngleTowardTarget({ Id = friendId, DestinationId = nearbyEnemyUnit })
		wait( 0.5, enemy.AIThreadName )

		local distanceToPlayer = GetDistance({ Id = friendId, DestinationId = nearbyEnemyUnit })
		if distanceToPlayer < attackDistance + bufferDistance then
			-- Player still in range, fire weapon
			FireWeaponFromUnit({ Weapon = "SmallFriendMelee", Id = friendId, DestinationId = nearbyEnemyUnit })
			-- Post-attack recover window
			wait( 1.0, enemy.AIThreadName )
		else
			-- Player moved out of range while preparing to attack, start over
		end

	end

end

function AttackerAI( enemy, currentRun )

	if enemy.DumbFireWeapons ~= nil then
		for k, weaponData in pairs( enemy.DumbFireWeapons ) do
			if weaponData.Name == nil then
				weaponData = WeaponData[weaponData]
				thread( DumbFireAttack, enemy, currentRun, weaponData )
			else
				thread( DumbFireAttack, enemy, currentRun, weaponData )
			end
		end
	end

	while IsAIActive( enemy, currentRun ) do
		-- Pickup Missing Equipment
		if AIPickupType ~= nil then
			PickupAI(enemy, enemy, currentRun)
		end

		enemy.WeaponName = SelectWeapon( enemy )
		DebugAssert({ Condition = enemy.WeaponName ~= nil, Text = "Enemy has no weapon!" })
		table.insert(enemy.WeaponHistory, enemy.WeaponName)

		local weaponAIData = ShallowCopyTable(enemy.DefaultAIData) or enemy
		if WeaponData[enemy.WeaponName] ~= nil and WeaponData[enemy.WeaponName].AIData ~= nil then
			OverwriteTableKeys( weaponAIData, WeaponData[enemy.WeaponName].AIData)
		end
		weaponAIData.WeaponName = enemy.WeaponName

		local targetId = GetTargetId(enemy, weaponAIData)

		if not CanAttack({ Id = enemy.ObjectId }) then
			enemy.AINotifyName = "CanAttack"..enemy.ObjectId
			NotifyOnCanAttack({ Id = enemy.ObjectId, Notify = enemy.AINotifyName })
			waitUntil( enemy.AINotifyName )
		end

		if targetId ~= nil then
			-- Pre-Attack Movement
			if weaponAIData.RetreatBeforeAttack then
				Retreat(enemy, weaponAIData, targetId)
				wait( 0.05, enemy.AIThreadName )
			end

			-- Movement
			MoveWithinRange( enemy, weaponAIData.MoveToId or targetId, weaponAIData )

			if weaponAIData.PreAttackVoiceLines ~= nil then
				thread( PlayVoiceLines, weaponAIData.PreAttackVoiceLines, nil, enemy )
			end

			-- Attack
			local attackSuccess = false
			while not attackSuccess do
				attackSuccess = AttackOnce( enemy, currentRun, targetId, weaponAIData )
				if not attackSuccess then
					enemy.AINotifyName = "CanAttack"..enemy.ObjectId
					NotifyOnCanAttack({ Id = enemy.ObjectId, Notify = enemy.AINotifyName })
					waitUntil( enemy.AINotifyName )
				end
			end

			if weaponAIData.PostAttackAI ~= nil then
				local fireFunction = _G[weaponAIData.PostAttackAI]
				fireFunction(enemy, weaponAIData, currentRun)
			end

			if enemy.AggroTetherId ~= nil and IsAlive({ Id = enemy.AggroTetherId }) then
				local distance = GetDistance({ Id = targetId, DestinationId = enemy.AggroTetherId })
				local tetherDistance = enemy.AggroTetherDistance or 500
				if distance > tetherDistance then
					SetAI(AggroAI, enemy, CurrentRun)
					return
				end
			end

			-- Post-Attack Movement
			if weaponAIData.RetreatAfterAttack then
				Retreat(enemy, weaponAIData, targetId)
				wait( 0.05, enemy.AIThreadName )
			end
		else
			if enemy.NoTargetMoveTowardsPlayer then
				MoveWithinRange( enemy, CurrentRun.Hero.ObjectId, weaponAIData )
			else
				MoveToRandomLocation( enemy, enemy.ObjectId, enemy.NoTargetWanderDistance or 100, enemy.NoTargetWanderDuration )
			end
			wait( enemy.NoTargetWanderDuration or 0.5, enemy.AIThreadName )
		end
	end
end

function SelectWeapon( enemy )
	local eligibleWeaponOptions = {}
	local forcedWeaponOptions = {}

	for k, weaponName in pairs(enemy.WeaponOptions) do
		if IsEnemyWeaponEligible( enemy, weaponName ) then
			if IsEnemyWeaponForced( enemy, weaponName ) then
				table.insert(forcedWeaponOptions, weaponName)
			else
				table.insert(eligibleWeaponOptions, weaponName)
			end
			--DebugPrint({ Text = "Option "..enemy.WeaponName })
		end
	end

	local nextWeapon = GetRandomValue(forcedWeaponOptions) or GetRandomValue(eligibleWeaponOptions)

	if nextWeapon == nil then
		if enemy.DisarmedWeapon ~= nil then
			--DebugPrint({ Text = "Equiping disarmed weapon" })
			nextWeapon = enemy.DisarmedWeapon
		end
	end

	enemy.WeaponName = nextWeapon or enemy.WeaponName
	--DebugPrint({ Text = "Selected Weapon: "..enemy.WeaponName })
	return enemy.WeaponName
end

function IsEnemyWeaponEligible( enemy, weaponName )
	if WeaponData[weaponName] == nil or WeaponData[weaponName].AIData == nil then
		return true
	end

	local weaponAIData = WeaponData[weaponName].AIData

	if weaponAIData.MinAttacksBetweenUse ~= nil then
		local attacksSinceWeapon = NumAttacksSinceWeapon( enemy, weaponName )
		--DebugPrint({ Text = "Attacks Since Use: "..attacksSinceWeapon })
		if attacksSinceWeapon >= 0 and attacksSinceWeapon < weaponAIData.MinAttacksBetweenUse then
			return false
		end
	end

	if weaponAIData.MaxConsecutiveUses ~= nil then
		local consecutiveAttacks = NumConsecutiveUses( enemy, weaponName )
		--DebugPrint({ Text = consecutiveAttacks })
		if consecutiveAttacks > weaponAIData.MaxConsecutiveUses then
			return false
		end
	end

	if weaponAIData.MaxPlayerDistance ~= nil then
		local distanceToPlayer = GetDistance({ Id = enemy.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		if distanceToPlayer > weaponAIData.MaxPlayerDistance then
			return false
		end
	end

	if weaponAIData.MinPlayerDistance ~= nil then
		local distanceToPlayer = GetDistance({ Id = enemy.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		if distanceToPlayer < weaponAIData.MinPlayerDistance then
			return false
		end
	end

	if weaponAIData.MaxActiveSpawns ~= nil then
		local spawnGroupName = weaponAIData.SpawnGroupName or "Spawner"..enemy.ObjectId
		local activeSpawns = GetIds({ Name = spawnGroupName })
		if activeSpawns ~= nil and TableLength(activeSpawns) >= weaponAIData.MaxActiveSpawns then
			return false
		end
	end

	if weaponAIData.RequiredEquipment ~= nil then
		for k, requiredEquipment in pairs(weaponAIData.RequiredEquipment) do
			if not Contains(enemy.Equipment, requiredEquipment) then
				return false
			end
		end
	end

	if not IsGameStateEligible( CurrentRun, weaponAIData ) then
		return false
	end

	return true
end

function IsEnemyWeaponForced( enemy, weaponName )
	if WeaponData[weaponName] == nil or WeaponData[weaponName].AIData == nil then
		return false
	end

	local weaponAIData = WeaponData[weaponName].AIData

	if enemy.ChainedWeapon ~= nil and enemy.ChainedWeapon == weaponName then
		return true
	end

	if weaponAIData.ForceWithinPlayerDistance ~= nil then
		local distanceToPlayer = GetDistance({ Id = enemy.ObjectId, DestinationId = CurrentRun.Hero.ObjectId })
		if distanceToPlayer < weaponAIData.ForceWithinPlayerDistance then
			return true
		end
	end

	if weaponAIData.ForceUseIfReady then
		return true
	end

	return false
end

function AttackAllies(enemy, currentRun)
	while IsAIActive( enemy, currentRun ) do
		local enemyIds = GetAllKeys( RequiredKillEnemies )
		local nearestEnemyId = RemoveRandomValue(enemyIds)

		if nearestEnemyId == enemy.ObjectId then
			nearestEnemyId = RemoveRandomValue(enemyIds)
		end

		if nearestEnemyId ~= nil then
			AttackOnce( enemy, currentRun, nearestEnemyId )
		else
			wait( enemy.PostAttackCooldown, enemy.AIThreadName )
		end
	end
end

function MoveWithinRange( enemy, targetId, weaponAIData )
	if weaponAIData == nil then
		weaponAIData = enemy
	end

	local attackDistance = weaponAIData.AIAttackDistance or 900

	-- Move to target
	Move({ Id = enemy.ObjectId, DestinationId = targetId, SuccessDistance = weaponAIData.MoveSuccessDistance or 32 })

	-- Wait until within attack range
	enemy.AINotifyName = "WithinDistance"..enemy.ObjectId

	local timeout = weaponAIData.AIMoveWithinRangeTimeout
	if timeout == nil and weaponAIData.AIMoveWithinRangeTimeoutMin ~= nil and weaponAIData.AIMoveWithinRangeTimeoutMax ~= nil then
		timeout = RandomFloat(weaponAIData.AIMoveWithinRangeTimeoutMin, weaponAIData.AIMoveWithinRangeTimeoutMax)
	end

	NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = targetId, Distance = attackDistance,
		StopsUnits = weaponAIData.AIRequireUnitLineOfSight, StopsProjectiles = weaponAIData.AIRequireProjectileLineOfSight,
		LineOfSightBuffer = weaponAIData.AILineOfSightBuffer,
		LineOfSightEndBuffer = weaponAIData.AILineOfSighEndBuffer,
		Notify = enemy.AINotifyName, Timeout = timeout })

	waitUntil( enemy.AINotifyName, enemy.AIThreadName )
end

function AttackOnce( enemy, currentRun, targetId, weaponAIData )
	if targetId == nil then
		targetId = currentRun.Hero.ObjectId
	end

	if weaponAIData.FireAtSelf then
		targetId = enemy.ObjectId
	end

	if weaponAIData == nil then
		weaponAIData = enemy
	end

	-- PRE ATTACK START
	Stop({ Id = enemy.ObjectId })
	if not CanAttack({ Id = enemy.ObjectId }) then
		return false
	end

	AngleTowardTarget({ Id = enemy.ObjectId, DestinationId = targetId })

	local distanceToTarget = GetDistance({ Id = enemy.ObjectId, DestinationId = targetId })
	if enemy.MeleeWeapon ~= nil and distanceToTarget < enemy.MeleeWeapon.AttackDistance then
		weaponAIData = MergeTables( enemy, enemy.MeleeWeapon )
		if weaponAIData.PreAttackFx then
			CreateAnimation({ DestinationId = enemy.ObjectId, Name = weaponAIData.PreAttackFx })
		end
	end

	if weaponAIData.PreAttackSound ~= nil then
		PlaySound({ Name = weaponAIData.PreAttackSound, Id = enemy.ObjectId })
	end
	if weaponAIData.PreAttackAnimation then
		SetAnimation({ DestinationId = enemy.ObjectId, Name = weaponAIData.PreAttackAnimation })
	end

	enemy.AttackWarningDestinationId = enemy.ObjectId
	if weaponAIData.AttackWarningAnimation ~= nil then
		if weaponAIData.AttackWarningAtTargetLocation then
			enemy.AttackWarningDestinationId = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = targetId })
		end
		CreateAnimation({ Name = weaponAIData.AttackWarningAnimation, DestinationId = enemy.AttackWarningDestinationId, ScaleRadius = weaponAIData.AttackWarningAnimationRadius })
	end

	if enemy.TetherIds ~= nil then
		for k, tetherId in ipairs( enemy.TetherIds ) do
			if enemy.Tethers[k] ~= nil and enemy.Tethers[k].OwnerPreAttackVelocity ~= nil then
				local angleToTarget = GetAngleBetween({ Id = tetherId, DestinationIds = { enemy.ObjectId, targetId } })
				ApplyForce({ Id = tetherId, Speed = enemy.Tethers[k].OwnerPreAttackVelocity, Angle = angleToTarget })
			end
		end
	end

	local preAttackDuration = weaponAIData.PreAttackDuration or 0.5
	if weaponAIData.PreAttackDuration == nil and weaponAIData.PreAttackDurationMin ~= nil and weaponAIData.PreAttackDurationMax ~= nil then
		preAttackDuration = RandomFloat(weaponAIData.PreAttackDurationMin, weaponAIData.PreAttackDurationMax)
	end

	local preAttackEndDuration = weaponAIData.PreAttackEndDuration or 0.5
	local preAttackStartDuration = math.max(preAttackDuration - preAttackEndDuration, 0)

	if weaponAIData.AIAimLine and weaponAIData.AIAimLineDuringCharge then
		CreateAimLine( enemy, weaponAIData, targetId )
	end

	if weaponAIData.AITrackTargetDuringCharge then
		Track({ Id = enemy.ObjectId, DestinationId = targetId })
	end

	if weaponAIData.PreAttackWaitForAnimation and weaponAIData.PreAttackAnimation ~= nil then
		enemy.AINotifyName = "PreAttackWaitForAnimation"..enemy.ObjectId
		NotifyOnAnimationTimeRemaining({ Id = enemy.ObjectId, Animation = weaponAIData.PreAttackAnimation, Remaining = preAttackEndDuration + 0.01, Notify = enemy.AINotifyName })
		waitUntil( enemy.AINotifyName )
	else
		wait( preAttackStartDuration, enemy.AIThreadName )
	end

	if weaponAIData.AIAimLine and not weaponAIData.AIAimLineDuringCharge then
		CreateAimLine( enemy, weaponAIData, targetId )
	end

	-- PRE ATTACK END
	Stop({ Id = enemy.ObjectId })
	if not CanAttack({ Id = enemy.ObjectId }) then
		return false
	end

	if weaponAIData.PreAttackFlashSound ~= nil then
		PlaySound({ Name = weaponAIData.PreAttackFlashSound, Id = enemy.ObjectId })
	end
	if weaponAIData.PreAttackEndShake then
		Shake({ Id = enemy.ObjectId, Speed = 400, Distance = 3, Duration = preAttackEndDuration })
		Flash({ Id = enemy.ObjectId, Speed = 1, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, Duration = preAttackEndDuration })
	end
	if weaponAIData.PreAttackEndShakeSound ~= nil then
		PlaySound({ Name = weaponAIData.PreAttackEndShakeSound, Id = enemy.ObjectId })
	end

	if weaponAIData.AIAimLine then
		FinishAimLine( enemy, weaponAIData )
	end

	wait( preAttackEndDuration, enemy.AIThreadName )

	if weaponAIData.AttackWarningAnimation ~= nil then
		StopAnimation({ Name = weaponAIData.AttackWarningAnimation, DestinationId = enemy.AttackWarningDestinationId })
	end

	if not CanAttack({ Id = enemy.ObjectId }) then
		return false
	end

	-- ATTACK
	if not AttackerFireWeapon( enemy, weaponAIData, currentRun, targetId ) then
		return false
	end
	if weaponAIData.FireFunctionName ~= nil then
		local fireFunction = _G[weaponAIData.FireFunctionName]
		fireFunction(enemy, weaponAIData, currentRun)
	end

	if weaponAIData.UnequipWeaponAfterUse then
		RemoveValue(enemy.WeaponOptions, enemy.WeaponName)
		DebugPrint({ Text = "Remove weapon: "..enemy.WeaponName })
	end

	if weaponAIData.LoseEquipmentOnUse ~= nil then
		for k, equipment in pairs(weaponAIData.LoseEquipmentOnUse) do
			RemoveValue(enemy.Equipment, equipment)
		end
	end

	if weaponAIData.RetreatLeapAfterUse then
		enemy.NeedsRetreatLeap = true
	end

	-- POST ATTACK
	local postAttackCooldown = weaponAIData.PostAttackCooldown
	if weaponAIData.PostAttackCooldown == nil and weaponAIData.PostAttackCooldownMin ~= nil and weaponAIData.PostAttackCooldownMax ~= nil then
		postAttackCooldown = RandomFloat(weaponAIData.PostAttackCooldownMin, weaponAIData.PostAttackCooldownMax)
	end

	wait( postAttackCooldown, enemy.AIThreadName )

	return true

end

function CreateAimLine( enemy, weaponAIData, targetId )
	local range = GetWeaponEffectiveRange({ Id = enemy.ObjectId, WeaponName = weaponAIData.WeaponName })
	if range <= 0 then
		return
	end
	local damageRadius = GetProjectileProperty({ Id = enemy.ObjectId, WeaponName = weaponAIData.WeaponName, Property = "DamageRadius" })
	local projectiles = GetWeaponDataValue({ Id = enemy.ObjectId, WeaponName = weaponAIData.WeaponName, Property = "NumProjectiles" }) or 1
	local projectileSpacing = GetWeaponDataValue({ Id = enemy.ObjectId, WeaponName = weaponAIData.WeaponName, Property = "ProjectileSpacing" }) or 0
	local stretchWidth = damageRadius + (projectiles * projectileSpacing)

	if projectileSpacing > 0 then
		-- Smashing parallel projectiles into 1 thick line for now
		CreateAnimationsBetween({ Animation = weaponAIData.AIAimLine, DestinationId = targetId, Id = enemy.ObjectId,
			Length = range, CustomAngle = 0, Stretch = true, StretchWidth = stretchWidth, UseZLocation = false, Group = "Shadows" })
	else

		local angleStartOffset = math.deg( GetWeaponDataValue({ Id = enemy.ObjectId, WeaponName = weaponAIData.WeaponName, Property = "ProjectileAngleStartOffset" }) or 0 )
		local angleOffset = math.deg( GetWeaponDataValue({ Id = enemy.ObjectId, WeaponName = weaponAIData.WeaponName, Property = "ProjectileAngleOffset" }) or 0 )

		for i = 1, projectiles do
			local steps = i - (projectiles / 2)
			local customAngle = -angleStartOffset + (steps * angleOffset)
			CreateAnimationsBetween({ Animation = weaponAIData.AIAimLine, DestinationId = targetId, Id = enemy.ObjectId,
				Length = range, CustomAngle = customAngle, Stretch = true, StretchWidth = stretchWidth, UseZLocation = false, Group = "Shadows" })
		end
	end
	if enemy.AimLinesCreated == nil then
		enemy.AimLinesCreated = {}
	end
	enemy.AimLinesCreated[weaponAIData.AIAimLine] = true
end

function CleanupAimLines( enemy )

	if enemy.AimLinesCreated == nil then
		return
	end

	for animName, v in pairs( enemy.AimLinesCreated ) do
		StopAnimation({ DestinationId = enemy.ObjectId, Name = animName, PreventChain = true })
	end
end

function FinishAimLine( enemy, weaponAIData )
	if weaponAIData.AIAimLine ~= nil then
		StopAnimation({ DestinationId = enemy.ObjectId, Name = weaponAIData.AIAimLine })
	end
end

-- Does nothing until attacked, then switches to AttackerAI permanently
function IdleUntilAggroAI( enemy, currentRun )

	if enemy.StartAggroed then
		AggroUnit(enemy)
	end
	enemy.IsAggroed = false


	if enemy.AggroMinimumDistance ~= nil then
		enemy.AINotifyName = "AggroMinimumDistance"..enemy.ObjectId

		NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId, Distance = enemy.AggroMinimumDistance, Notify = enemy.AINotifyName })
		waitUntil( enemy.AINotifyName )
	end

	while IsAIActive( enemy, currentRun ) do

		-- Convert to AttackerAI permanently
		if enemy.IsAggroed then
			Flash({ Id = enemy.ObjectId, Speed = 0.5, MinFraction = 1.0, MaxFraction = 0.0, Color = Color.Red, ExpireAfterCycle = true })
			PlaySound({ Name = enemy.IsAggroedSound or "/Leftovers/SFX/ImpRef01_GoDown", Id = enemy.ObjectId })
			thread( InCombatText, enemy.ObjectId, "Startled", 0.45 )
			local aiOption = GetRandomValue( enemy.AIOptions )
			SetAI( aiOption, enemy, CurrentRun )
			return
		end

		wait( 0.5, enemy.AIThreadName )

	end
end

-- Wanders until the player is within aggro range, then switches to AttackerAI permanently
function AggroAI( enemy, currentRun )
	enemy.CanBeAggroed = true

	if enemy.StartAggroed then
		AggroUnit( enemy )
		return
	end
	enemy.IsAggroed = false

	local aggroRange = enemy.AIAggroRange or 500

	-- Return to aggro tether
	if enemy.AggroTetherId ~= nil and IsAlive({ Id = enemy.AggroTetherId }) then
		Move({ Id = enemy.ObjectId, DestinationId = enemy.AggroTetherId, Mode = "Precise" })
		enemy.AINotifyName = "ReturnToTether"..enemy.ObjectId

		NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = enemy.AggroTetherId, Distance = 100, Notify = enemy.AINotifyName})
		waitUntil( enemy.AINotifyName )
	end

	local wanderDistance = enemy.AIWanderDistance or 100
	local originalPosition = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = enemy.ObjectId, Group = "Standing" })

	while IsAIActive( enemy, currentRun ) and not enemy.IsAggroed do
		-- Move to a random location within tether
		local randomNewTargetId = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = originalPosition, OffsetX = RandomFloat(-wanderDistance, wanderDistance), OffsetY = RandomFloat(-wanderDistance, wanderDistance), Group = "Standing" })
		Move({ Id = enemy.ObjectId, DestinationId = randomNewTargetId, Mode = "Precise" })

		local aggroOriginId = enemy.ObjectId

		if enemy.AggroTetherId ~= nil and IsAlive({ Id = enemy.AggroTetherId }) then
			aggroOriginId = enemy.AggroTetherId
		end

		-- Within aggro range
		if not enemy.IsAggroed then
			enemy.AINotifyName = "WithinAggroRange"..enemy.ObjectId

			NotifyWithinDistance({ Id = aggroOriginId, DestinationId = currentRun.Hero.ObjectId, Distance = aggroRange, Notify = enemy.AINotifyName, Timeout = 1.5})
			waitUntil( enemy.AINotifyName )

			if not _eventTimeoutRecord[enemy.AINotifyName] then
				AggroUnit( enemy )
			end
		end

		if enemy.AggroIfLastAlive and TableLength( RequiredKillEnemies ) == 1 then
			AggroUnit( enemy )
		end

		wait( 0.5, enemy.AIThreadName )
		Destroy({ Id = randomNewTargetId })
	end
end

function AggroUnit( enemy, useReactionTime )

	if enemy.IsAggroed then
		return
	end

	enemy.IsAggroed = true

	if useReactionTime then
		local reactionTime = enemy.AggroReactionTime
		if enemy.AggroReactionTime == nil and enemy.AggroReactionTimeMin ~= nil and enemy.AggroReactionTimeMax ~= nil then
			reactionTime = RandomFloat(enemy.AggroReactionTimeMin, enemy.AggroReactionTimeMax)
		end
		wait(reactionTime, enemy.AIThreadName)
	end

	PlaySound({ Name = enemy.IsAggroedSound or "/Leftovers/SFX/ImpRef01_GoDown", Id = enemy.ObjectId })
	Stop({ Id = enemy.ObjectId })
	AngleTowardTarget({ Id = enemy.ObjectId, DestinationId = GetTargetId(enemy)})
	thread( InCombatText, enemy.ObjectId, "Alerted", 0.45, { OffsetY = enemy.HealthBarOffsetY } )
	if enemy.AggroAnimation ~= nil then
		SetAnimation({ DestinationId = enemy.ObjectId, Name = enemy.AggroAnimation })
	end
	wait( enemy.AggroDuration, enemy.AIThreadName )

	thread( AggroNearbyUnits, enemy )

	local newAI = enemy.PostAggroAI or AttackerAI
	SetAI( newAI, enemy, CurrentRun )
	return
end

function AggroNearbyUnits( enemy )

	for otherEnemyId, otherEnemy in pairs( ActiveEnemies ) do
		if otherEnemy ~= nil and otherEnemy.CanBeAggroed and not otherEnemy.IsAggroed and enemy.ObjectId ~= otherEnemyId then
			local aggroRange = otherEnemy.AIAggroRange or 0
			if enemy.ChainAggroAllEnemies or GetDistance({ Id = enemy.ObjectId, DestinationId = otherEnemyId }) < aggroRange then
				thread( AggroUnit, otherEnemy, true )
			end
		end
	end

end

function HideAndPeekAI( enemy, currentRun )

	while IsAIActive( enemy, currentRun ) do

		if not CanAttack({ Id = enemy.ObjectId }) then
			enemy.AINotifyName = "CanAttack"..enemy.ObjectId
			NotifyOnCanAttack({ Id = enemy.ObjectId, Notify = enemy.AINotifyName })
			waitUntil( enemy.AINotifyName )
		end

		if HasTarget( enemy ) then

			-- Pick weapon
			enemy.WeaponName = SelectWeapon( enemy )
			DebugAssert({ Condition = enemy.WeaponName ~= nil, Text = "Enemy has no weapon!" })
			table.insert( enemy.WeaponHistory, enemy.WeaponName )

			local aiData = ShallowCopyTable( enemy.DefaultAIData ) or enemy
			if WeaponData[enemy.WeaponName] ~= nil and WeaponData[enemy.WeaponName].AIData ~= nil then
				OverwriteTableKeys( aiData, WeaponData[enemy.WeaponName].AIData )
			end
			aiData.WeaponName = enemy.WeaponName

			local targetId = GetTargetId(enemy, aiData)

			-- Retreat if target is too close
			local distanceToTarget = GetDistance({ Id = enemy.ObjectId, DestinationId = targetId })
			if aiData.AIRetreatDistance ~= nil and distanceToTarget < aiData.AIRetreatDistance then
				Retreat(enemy, aiData, targetId)
			end

			-- Hide behind cover if found
			local coverId = GetClosest({ Id = enemy.ObjectId, DestinationNames = { "Standing" }, StopsProjectiles = true })
			if coverId > 0 then
				Move({ Id = enemy.ObjectId, DestinationId = coverId, LiveOffsetFromId = targetId, LiveOffsetDistance = aiData.CoverHugDistance, SuccessDistance = 50 })
			end
			wait( aiData.TakeCoverDuration, enemy.AIThreadName )

			-- Wait to be re-aggroed
			Stop({ Id = enemy.ObjectId })
			local enemyId = enemy.ObjectId
			enemy.AINotifyName = "WaitingForAggro"..enemy.ObjectId

			NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId, Distance = aiData.AIAggroRange, Notify = enemy.AINotifyName })
			waitUntil( enemy.AINotifyName )
			wait( 0.1, enemy.AIThreadName )

			-- Peek
			if aiData.PeekMoveSpeed ~= nil then
				SetUnitProperty({ Property = "Speed", Value = aiData.PeekMoveSpeed, DestinationId = enemy.ObjectId })
			end
			MoveWithinRange( enemy, targetId, aiData )
			if aiData.PeekMoveSpeed ~= nil then
				SetUnitProperty({ Property = "Speed", Value = enemy.MoveSpeed, DestinationId = enemy.ObjectId })
			end

			-- Fire
			AttackOnce( enemy, currentRun, targetId, aiData )

		else
			wait( 1.0, enemy.AIThreadName )
		end
	end

end

function SurroundAI( enemy, currentRun )
	SurroundEnemiesAttacking = SurroundEnemiesAttacking or {}

	while IsAIActive( enemy, currentRun ) do

		if not CanAttack({ Id = enemy.ObjectId }) then
			enemy.AINotifyName = "CanAttack"..enemy.ObjectId
			NotifyOnCanAttack({ Id = enemy.ObjectId, Notify = enemy.AINotifyName })
			waitUntil( enemy.AINotifyName )
		end

		if HasTarget( enemy ) then

			-- Pick weapon
			enemy.WeaponName = SelectWeapon( enemy )
			DebugAssert({ Condition = enemy.WeaponName ~= nil, Text = "Enemy has no weapon!" })
			table.insert( enemy.WeaponHistory, enemy.WeaponName )

			local aiData = ShallowCopyTable(enemy.DefaultAIData) or enemy
			if WeaponData[enemy.WeaponName] ~= nil and WeaponData[enemy.WeaponName].AIData ~= nil then
				OverwriteTableKeys( aiData, WeaponData[enemy.WeaponName].AIData)
			end
			aiData.WeaponName = enemy.WeaponName

			local targetId = GetTargetId( enemy, aiData )
			Move({ Id = enemy.ObjectId, DestinationId = targetId, LiveOffsetFromId = enemy.ObjectId, LiveOffsetDistance = aiData.SurroundDistance, LiveOffsetAngle = 180, SuccessDistance = 50 })
			wait( aiData.StandOffTime, enemy.AIThreadName )

			if GetDistance({ Id = enemy.ObjectId, DestinationId = targetId }) <= aiData.AIAttackDistance and ( aiData.MaxAttackers == nil or TableLength( SurroundEnemiesAttacking ) < aiData.MaxAttackers ) then
				SurroundEnemiesAttacking[enemy.ObjectId] = true
				AttackOnce( enemy, currentRun, targetId, aiData )
				SurroundEnemiesAttacking[enemy.ObjectId] = nil
			end

		else
			wait( 1.0, enemy.AIThreadName )
		end
	end

end

function LeapIntoRangeAI( enemy, currentRun )
	LeapPointsOccupied = LeapPointsOccupied or {}

	while IsAIActive( enemy, currentRun ) do
		-- Pick weapon
		enemy.WeaponName = SelectWeapon( enemy )
		DebugAssert({ Condition = enemy.WeaponName ~= nil, Text = "Enemy has no weapon!" })
		table.insert( enemy.WeaponHistory, enemy.WeaponName )

		local aiData = ShallowCopyTable( enemy.DefaultAIData ) or enemy
		if WeaponData[enemy.WeaponName] ~= nil and WeaponData[enemy.WeaponName].AIData ~= nil then
			OverwriteTableKeys( aiData, WeaponData[enemy.WeaponName].AIData )
		end
		aiData.WeaponName = enemy.WeaponName

		local targetId = GetTargetId( enemy, aiData )

		if not CanAttack({ Id = enemy.ObjectId }) then
			enemy.AINotifyName = "CanAttack"..enemy.ObjectId
			NotifyOnCanAttack({ Id = enemy.ObjectId, Notify = enemy.AINotifyName })
			waitUntil( enemy.AINotifyName )
		end

		if targetId ~= nil then
			-- Check if player is too far or has no path
			local needsLeap = false
			local distanceToPlayer = GetDistance({ Id = enemy.ObjectId, DestinationId = targetId })
			if aiData.LeapWhenTargetBeyondDistance ~= nil and distanceToPlayer > aiData.LeapWhenTargetBeyondDistance then
				needsLeap = true
			elseif aiData.LeapWhenTargetOutOfSight then
				local hasLineOfSight = HasLineOfSight({ Id = enemy.ObjectId, DestinationId = targetId, StopsProjectiles = false, StopsUnits = true, PreferAvoidUnits = true })
				if not hasLineOfSight then
					needsLeap = true
				end
			end

			if needsLeap then
				-- Leap to close gap
				Leap(enemy, aiData, targetId )
			end

			if enemy.NeedsRetreatLeap then
				Leap(enemy, aiData, targetId, "Retreat" )
				enemy.NeedsRetreatLeap = false
				if aiData.DeaggroAfterRetreat then
					SetAI(AggroAI, enemy, CurrentRun)
				end
			elseif enemy.NeedsFlankLeap then
				Leap(enemy, aiData, targetId, "Flank" )
				enemy.NeedsFlankLeap = false
			end

			MoveWithinRange( enemy, targetId, aiData )
			if GetDistance({ Id = enemy.ObjectId, DestinationId = targetId }) <= aiData.AIAttackDistance then
				AttackOnce( enemy, currentRun, targetId, aiData )
			end

			if aiData.PostAttackAI ~= nil then
				local fireFunction = _G[aiData.PostAttackAI]
				fireFunction(enemy, aiData, currentRun)
			end

			if aiData.PickupIfAvailable ~= nil then
				for k, pickupType in pairs(aiData.PickupIfAvailable) do
					if IsPickupAvailable(currentRun, enemy, pickupType) then
						aiData.AIPickupType = pickupType
						PickupAI(enemy, aiData, currentRun)
					end
				end
			end

			-- Post-Attack Movement
			if aiData.RetreatAfterAttack then
				Retreat(enemy, aiData, targetId)
				wait( 0.05, enemy.AIThreadName )
			end

			if aiData.RepositionLeap then
				Leap(enemy, aiData, targetId )
			end
		else
			if enemy.NeedsRetreatLeap then
				Leap(enemy, aiData, targetId, "Retreat" )
				enemy.NeedsRetreatLeap = false
				if aiData.DeaggroAfterRetreat then
					SetAI(AggroAI, enemy, CurrentRun)
				end
			end

			wait( 1.0, enemy.AIThreadName )
		end
	end
end

function Leap( enemy, aiData, targetId, leapType )
	local leapTargetId = nil
	local validPoints = {}
	if leapType == "Flank" then
		-- Needs to pick a point on the other side of the player
		leapTargetId = targetId
	elseif leapType == "Retreat" then
		local nearbyPoints = GetClosestIds({ Id = targetId, DestinationName = "SpawnPoints", Distance = aiData.RetreatLeapDistance })
		for k, pointId in pairs(nearbyPoints) do
			if LeapPointsOccupied[pointId] == nil then
				local distanceTargetToPoint = GetDistance({ Id = targetId, DestinationId = pointId })
				local minDistance = aiData.RetreatLeapMinDistance or 0
				if distanceTargetToPoint > minDistance then
					table.insert(validPoints, pointId)
				end
			end
		end
	else
		local nearbyPoints = GetClosestIds({ Id = targetId, DestinationName = "SpawnPoints", Distance = aiData.LeapOffsetRange })
		for k, pointId in pairs(nearbyPoints) do
			if LeapPointsOccupied[pointId] == nil then
				table.insert(validPoints, pointId)
			end
		end
	end
	leapTargetId = GetRandomValue(validPoints)

	if leapTargetId == nil then
		DebugPrint({ Text = "No valid leap target found!" })
		return
	end

	if enemy.LeapPointOccupied ~= nil then
		LeapPointsOccupied[enemy.LeapPointOccupied] = nil
	end

	LeapPointsOccupied[leapTargetId] = true
	enemy.LeapPointOccupied = leapTargetId

	local lockedTargetId = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = leapTargetId })
	if aiData.LeapWarningAnimation ~= nil then
		CreateAnimation({ Name = aiData.LeapWarningAnimation, DestinationId = lockedTargetId })
	end

	local immuneToForceReset = GetThingDataValue({ Id = enemy.ObjectId, Property = "ImmuneToForce" })
	local immuneToStunReset = GetUnitDataValue({ Id = enemy.ObjectId, Property = "ImmuneToStun" })
	SetThingProperty({ DestinationId = enemy.ObjectId, Property = "ImmuneToForce", Value = true })
	SetUnitProperty({ DestinationId = enemy.ObjectId, Property = "ImmuneToStun", Value = true })

	AngleTowardTarget({ Id = enemy.ObjectId, DestinationId = lockedTargetId })
	SetAnimation({ DestinationId = enemy.ObjectId, Name = aiData.LeapChargeAnimation })
	PlaySound({ Name = aiData.LeapChargeSound, Id = enemy.ObjectId })
	wait( aiData.LeapPrepareTime, enemy.AIThreadName )

	SetUnitProperty({ DestinationId = enemy.ObjectId, Property = "CollideWithObstacles", Value = false })
	SetUnitProperty({ DestinationId = enemy.ObjectId, Property = "CollideWithUnits", Value = false })
	SetInvulnerable({ Id = enemy.ObjectId })
	AngleTowardTarget({ Id = enemy.ObjectId, DestinationId = lockedTargetId })
	ApplyForce({ Id = enemy.ObjectId, Angle = GetAngleBetween({ Id = enemy.ObjectId, DestinationId = lockedTargetId }), Speed = aiData.LeapSpeed, SelfApplied = true })
	local distanceToTarget = GetDistance({ Id = enemy.ObjectId, DestinationId = lockedTargetId })
	local neededHangTime = distanceToTarget / aiData.LeapSpeed
	ApplyUpwardForce({ Id = enemy.ObjectId, HangTime = neededHangTime })
	PlaySound({ Name = aiData.LeapSound or "/Leftovers/SFX/HarpDash", Id = enemy.ObjectId })
	wait( neededHangTime, enemy.AIThreadName )
	-- Landed
	SetAnimation({ DestinationId = enemy.ObjectId, Name = aiData.LeapLandingAnimation })
	PlaySound({ Name = aiData.LeapLandingSound, Id = enemy.ObjectId })
	if aiData.LeapWarningAnimation ~= nil then
		StopAnimation({ Name = aiData.LeapWarningAnimation, DestinationId = lockedTargetId })
	end
	Destroy({ Id = lockedTargetId })
	SetUnitProperty({ DestinationId = enemy.ObjectId, Property = "CollideWithObstacles", Value = true })
	SetUnitProperty({ DestinationId = enemy.ObjectId, Property = "CollideWithUnits", Value = true })

	SetThingProperty({ DestinationId = enemy.ObjectId, Property = "ImmuneToForce", Value = immuneToForceReset })
	SetUnitProperty({ DestinationId = enemy.ObjectId, Property = "ImmuneToStun", Value = immuneToStunReset })
	SetVulnerable({ Id = enemy.ObjectId })
	wait( aiData.LeapRecoveryTime, enemy.AIThreadName )
end

function AttackerFireWeapon( enemy, weaponAIData, currentRun, targetId )

	if weaponAIData.AttackSound ~= nil then
		PlaySound({ Name = weaponAIData.AttackSound, Id = enemy.ObjectId })
	end

	local fireTicks = weaponAIData.FireTicks or 1
	if weaponAIData.AIFireTicksMin ~= nil and weaponAIData.AIFireTicksMax ~= nil then
		fireTicks = RandomInt( weaponAIData.AIFireTicksMin, weaponAIData.AIFireTicksMax )
	end
	local fireCooldown = weaponAIData.FireCooldown or weaponAIData.AIFireTicksCooldown

	for fireTick = 1, fireTicks, 1 do

		if weaponAIData.PreFireAnimation and weaponAIData.PreFireDuration then
			SetAnimation({ DestinationId = enemy.ObjectId, Name = weaponAIData.PreFireAnimation })
			wait( weaponAIData.PreFireDuration, enemy.AIThreadName )
			if not CanAttack({ Id = enemy.ObjectId }) then
				return false
			end
		end

		if weaponAIData.AIAngleTowardsPlayerWhileFiring then
			AngleTowardTarget({ Id = enemy.ObjectId, DestinationId = targetId })
		end
		if weaponAIData.FireAnimation then
			SetAnimation({ DestinationId = enemy.ObjectId, Name = weaponAIData.FireAnimation })
		end

		if weaponAIData.AttackSlots ~= nil then
			local numAttacks = weaponAIData.AttackSlotsPerTick or RandomInt(weaponAIData.AttackSlotsPerTickMin, weaponAIData.AttackSlotsPerTickMax)
			local attackSlots = DeepCopyTable(weaponAIData.AttackSlots)
			local removeNum = TableLength(weaponAIData.AttackSlots) - numAttacks
			for k = 1, removeNum, 1 do
				local value = RemoveRandomValue(attackSlots)
			end
			for k, attackSlot in pairs(attackSlots) do
				local offset = CalcOffset(math.rad(attackSlot.Angle or 0), attackSlot.OffsetDistance or 0)
				if attackSlot.OffsetScaleY then
					offset.Y = offset.Y * attackSlot.OffsetScaleY
				end
				local targetOffset = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = targetId, OffsetX = offset.X, OffsetY = offset.Y })

				FireWeaponFromUnit({ Weapon = weaponAIData.WeaponName, Id = enemy.ObjectId, DestinationId = targetOffset, AutoEquip = true })
				Destroy({ Id = targetOffset })
				wait( 0.01, enemy.AIThreadName )
			end
		else
			FireWeaponFromUnit({ Weapon = weaponAIData.WeaponName, Id = enemy.ObjectId, DestinationId = targetId, AutoEquip = true })
		end

		if weaponAIData.AIAimLine and weaponAIData.AIAimLinePerTick then
			CreateAimLine( enemy, weaponAIData, targetId )
		end

		wait( fireCooldown, enemy.AIThreadName )

		if weaponAIData.AIAimLine and weaponAIData.AIAimLinePerTick then
			FinishAimLine( enemy, weaponAIData )
		end
	end

	wait( weaponAIData.FireDuration, enemy.AIThreadName )

	-- Post-attack recover window
	if weaponAIData.PostAttackAnimation then
		SetAnimation({ DestinationId = enemy.ObjectId, Name = weaponAIData.PostAttackAnimation })
	end

	wait( weaponAIData.PostAttackDuration, enemy.AIThreadName )

	return true

end

function HarpyAI( enemy, currentRun )

	while IsAIActive( enemy, currentRun ) do

		local attackRoutine = RandomInt(1, 2)
		if attackRoutine == 1 then
			-- ranged attack
			MoveToHeroUnitAndAttack( enemy, currentRun, enemy.WeaponMandatory[1] )
		elseif attackRoutine == 2 then
			-- lunge attack
			AttackFromCurrentPosition( enemy, currentRun, enemy.WeaponMandatory[2] )
		end

	end
end

function TreasureAI( enemy, currentRun )
	local lifeDuration = enemy.AILifeDuration or 10
	thread(DelayedTreasureAIKill, enemy, lifeDuration, currentRun)

	local wanderDistance = enemy.AIWanderDistance or 500
	enemy.Pickups = 0

	while IsAIActive( enemy, currentRun ) do
		-- If there is a bloodstone, go get it
		if enemy.AIMaxPickups == nil or enemy.Pickups < enemy.AIMaxPickups then
			local pickedUp = PickupAI(enemy, nil, currentRun)

			if pickedUp then
				SetLifeProperty({ Property = "Health", Value = enemy.HealthMax, DestinationId = enemy.ObjectId, DataValue = false })
				thread(UpdateHealthBar, enemy)
			end
		end

		-- Retreat if player is too close
		local distanceToPlayer = GetDistance({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId })
		if distanceToPlayer < enemy.AIRetreatDistance then
			Retreat(enemy, enemy, currentRun.Hero.ObjectId)
		else
			MoveToRandomLocation(enemy, enemy.ObjectId, wanderDistance)
		end

		wait( 0.1, enemy.AIThreadName )
	end
end

function DelayedTreasureAIKill( enemy, delay, currentRun )
	local flashBuffer = 5

	wait( delay - flashBuffer, enemy.AIThreadName )
	thread( InCombatText, enemy.ObjectId, "TreasureImpWarning", 3 )
	Flash({ Id = enemy.ObjectId, Speed = 2, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, Duration = flashBuffer })
	wait( flashBuffer, enemy.AIThreadName )

	thread( InCombatText, enemy.ObjectId, "Escaped", 3 )
	if IsAIActive( enemy, currentRun ) then
		enemy.MoneyDropOnDeath = nil
		enemy.AmmoDropOnDeath = nil
		Destroy({ Id = enemy.ObjectId })
	end
end

function MoveToRandomLocation( enemy, originId, radius, radiusMin, timeout )
	-- Move to a random location
	local randomOffsetX = RandomFloat( radiusMin or 0, radius )
	local randomOffsetY = RandomFloat( radiusMin or 0, radius )
	if CoinFlip() then
		randomOffsetX = randomOffsetX * -1
	end
	if CoinFlip() then
		randomOffsetY = randomOffsetY * -1
	end
	local randomNewTargetId = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = originId, OffsetX = randomOffsetX, OffsetY = randomOffsetY, Group = "Standing" })
	Move({ Id = enemy.ObjectId, DestinationId = randomNewTargetId, Mode = "Precise" })

	-- Wait until within range of target positon
	enemy.AINotifyName = "WithinDistance"..enemy.ObjectId

	NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = randomNewTargetId, Distance = 50, Notify = enemy.AINotifyName, Timeout = timeout or 3.0 })
	waitUntil( enemy.AINotifyName )

	Destroy({ Id = randomNewTargetId })
end

function DumbFireAttack( enemy, currentRun, weaponData )
	local weaponName = weaponData.Name
	local fireTicks = weaponData.FireTicks or 1
	local fireCooldown = weaponData.FireCooldown or 0.1
	local fireInterval = weaponData.FireInterval or 3
	local angleTowardsHero = weaponData.AngleToHero or false

	EquipWeapon({ Name = weaponName, DestinationId = enemy.ObjectId })
	wait( fireInterval, enemy.AIThreadName )
	while IsAIActive( enemy, currentRun ) do
		for fireTick = 1, fireTicks, 1 do
			if angleTowardsHero then
				AngleTowardTarget({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId })
			end
			FireWeaponFromUnit({ Weapon = weaponName, Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId })
			wait( fireCooldown, enemy.AIThreadName )
		end
		wait( fireInterval, enemy.AIThreadName )
	end

end

function AttackRandomLocation( enemy, currentRun )
	local radius = enemy.AIAttackDistance or 500

	local randomNewTargetId = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = enemy.ObjectId, OffsetX = RandomFloat(-radius, radius), OffsetY = RandomFloat(-radius, radius), Group = "Standing" })

	AttackOnce(enemy, currentRun, randomNewTargetId)

	Destroy({ Id = randomNewTargetId })
end

function LightningStormAI( enemy, currentRun )

	while IsAIActive( enemy, currentRun ) do
		local lightningTargetIds = {}

		-- Create Lightning targets
		-- First one is always at the player's position
		lightningTargetIds[1] = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = CurrentRun.Hero.ObjectId })

		-- The rest of them will be within a radom range of the player's position
		for i=2, enemy.LightningCount, 1 do
			lightningTargetIds[i] = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = CurrentRun.Hero.ObjectId, OffsetX = RandomFloat(-enemy.AttackRadius, enemy.AttackRadius), OffsetY = RandomFloat(-enemy.AttackRadius, enemy.AttackRadius) })
		end

		-- Fire weapon
		for i=1, enemy.LightningCount, 1 do
			FireWeaponFromUnit({ Weapon = enemy.WeaponName, Id = enemy.ObjectId, DestinationId = lightningTargetIds[i] })
			local delay = RandomFloat(enemy.LightningDelayMin, enemy.LightningDelayMax)
			wait( delay, enemy.AIThreadName )
		end

		-- Increase intensity
		if enemy.LightningCount < enemy.MaxLightningCount then
			enemy.LightningCount = enemy.LightningCount + enemy.LightningCountIncrease
			enemy.AttackRadius = enemy.AttackRadius + enemy.AttackRadiusIncrease
		end

		Destroy({ Ids = lightningTargetIds })

		-- Wait for cooldown
		wait( enemy.PostAttackCooldown, enemy.AIThreadName )
	end
end

function AttackAndDie( enemy, currentRun )
	wait( 0.1, enemy.AIThreadName )

	local aiData = ShallowCopyTable(enemy.DefaultAIData) or enemy
	if WeaponData[enemy.WeaponName] ~= nil and WeaponData[enemy.WeaponName].AIData ~= nil then
		OverwriteTableKeys( aiData, WeaponData[enemy.WeaponName].AIData)
	end

	if enemy.DisplayAttackTimer then
		local attackDuration = enemy.PreAttackDuration
		thread( HandleAttackTimer, enemy, attackDuration )
	end

	local targetId = GetTargetId( enemy, aiData )
	AttackOnce( enemy, currentRun, targetId, aiData )

	Destroy({ Id = enemy.ObjectId })
end

function HandleAttackTimer( enemy, attackDuration )
	local offsetY = enemy.AttackTimerOffsetY or -150

	local textBoxAnchor = SpawnObstacle({ Name = "BlankObstacle", Group = "Combat_UI_World", DestinationId = enemy.ObjectId, OffsetY = offsetY })
	enemy.AttackTimerId = textBoxAnchor
	Attach({ Id = textBoxAnchor, DestinationId = enemy.ObjectId, OffsetY = offsetY - 20 })
	CreateTextBox({ Id = textBoxAnchor, Text = attackDuration, FontSize = 18, Font = "AlegreyaSansSCBold",
			ShadowOffset = {0, 2}, ShadowBlur = 0, ShadowColor = {0,0,0,1}, ShadowOffset = {0, 4}, OutlineThickness = 2, OutlineColor = {0.0, 0.0, 0.0,1}, AutoSetDataProperties = false })

	for i = 1, attackDuration do
		ModifyTextBox({ Id = textBoxAnchor, Text = attackDuration - i + 1 })
		wait( 1.0, enemy.AIThreadName )
	end

	Destroy({ Id = textBoxAnchor })
end

function SpawnerAI(enemy, currentRun)
	local spawnBurstDelay = enemy.SpawnBurstDelay or 5.0
	local spawnsPerBurst = enemy.SpawnsPerBurst or 3
	local spawnRate = enemy.SpawnRate or 0.5
	local spawnRadius = enemy.SpawnRadius or 300
	local spawnDelay = enemy.SpawnDelay or 0

	local enemyId = enemy.ObjectId
	local spawnGroupName = "Spawner"..enemyId

	while IsAIActive( enemy, currentRun ) do
		local originalColor = enemy.Color

		for i=1, spawnsPerBurst do
			if NumAlive({ Name = spawnGroupName }) < enemy.MaxActiveSpawns then

				if enemy.SpawnSound ~= nil then
					PlaySound({ Name = enemy.SpawnSound, Id = enemy.ObjectId })
				end
				if enemy.SpawnColor ~= nil then
					SetColor({ Color = enemy.SpawnColor, Id = enemy.ObjectId })
				end

				if enemy.SpawnAnimation then
					SetAnimation({ DestinationId = enemy.ObjectId, Name = enemy.SpawnAnimation })
				end

				wait( spawnDelay, enemy.AIThreadName )

				-- Spawn enemy
				local spawnName = GetRandomValue(enemy.SpawnerOptions)

				local enemyData = EnemyData[spawnName]
				local newEnemy = DeepCopyTable( enemyData )
				ClearLootDrops( newEnemy )
				newEnemy.SkipChallengeKillCounts = true

				local offsetX = RandomInt(-spawnRadius, spawnRadius)
				local offsetY = RandomInt(-spawnRadius, spawnRadius)
				newEnemy.ObjectId = SpawnUnit({ Name = spawnName, Group = "Standing", DestinationId = enemy.ObjectId, OffsetX = offsetX, OffsetY = offsetY, ForceToValidLocation = true, DoActivatePresentation = false })

				if enemy.SpawnedUnitAnimation ~= nil then
					CreateAnimation({ Name = enemy.SpawnedUnitAnimation, DestinationId = newEnemy.ObjectId, Scale = 1.0 })
					newEnemy.SpawnedUnitAnimation = enemy.SpawnedUnitAnimation
				end

				if enemy.SpawnedAggroTetherDistance ~= nil then
					newEnemy.AggroTetherId = enemyId
					newEnemy.AggroTetherDistance = enemy.SpawnedAggroTetherDistance
				end
				SetupEnemyObject( newEnemy, CurrentRun )
				AddToGroup({ Id = newEnemy.ObjectId, Name = spawnGroupName })
				newEnemy.SkipActiveCount = true

				wait( spawnRate - spawnDelay, enemy.AIThreadName )
			end
		end

		if enemy.PostSpawnAnimation then
			SetAnimation({ DestinationId = enemy.ObjectId, Name = enemy.PostSpawnAnimation })
		end
		if enemy.SpawnColor ~= nil then
			SetColor({ Color = originalColor, Id = enemy.ObjectId, Duration = enemy.PostAttackCooldown })
		end

		wait( spawnBurstDelay, enemy.AIThreadName )
	end
end

function ClearLootDrops( enemyData )
	enemyData.MoneyDropOnDeath = nil
	enemyData.MoneyDropOnHit = nil
	enemyData.AmmoDropOnDeath = nil
end

function GardenerAI( enemy, currentRun ) -- Wanders around and plants stuff
	local wanderDistance = enemy.AIWanderDistance or 500

	if enemy.DumbFireWeapons ~= nil then
		for k, weaponData in pairs( enemy.DumbFireWeapons ) do
			if weaponData.Name == nil then
				weaponData = WeaponData[weaponData]
				thread( DumbFireAttack, enemy, currentRun, weaponData )
			else
				thread( DumbFireAttack, enemy, currentRun, weaponData )
			end
		end
	end

	local enemyId = enemy.ObjectId
	local spawnGroupName = "Spawner"..enemyId
	while IsAIActive( enemy, currentRun ) do
		if not enemy.IsLastEnemy then
			local numAlive = TableLength( RequiredKillEnemies )
			if numAlive == 1 and GetRemainingSpawns(currentRun, currentRun.CurrentRoom, currentRun.CurrentRoom.Encounter) == 0 then
				if enemy.LastEnemyDataOverrides ~= nil then
					OverwriteTableKeys(enemy, enemy.LastEnemyDataOverrides)
					enemy.IsLastEnemy = true
				end
			end
		end

		-- Retreat if player is too close
		local distanceToPlayer = GetDistance({ Id = enemy.ObjectId, DestinationId = currentRun.Hero.ObjectId })
		if distanceToPlayer < enemy.AIRetreatDistance then
			Retreat(enemy, enemy, currentRun.Hero.ObjectId)
		elseif distanceToPlayer > enemy.AIMaxDistanceFromPlayer then
			MoveWithinRange( enemy, currentRun.Hero.ObjectId )
		else
			MoveToRandomLocation(enemy, enemy.ObjectId, wanderDistance)
		end

		wait( 0.2, enemy.AIThreadName )

		-- Drop
		LayDrop( enemy, enemy, currentRun )

	end
end

function BlendInAI( enemy, currentRun )

	local aiData = enemy.DefaultAIData or enemy
	local firstLoop = true

	while IsAIActive( enemy, currentRun ) do
		-- Find target to blend with
		local blendWithId = GetClosestUnitOfType({ Id = enemy.ObjectId, DestinationNames = aiData.BlendWithNames, MinDistance = aiData.BlendMinDistance, Distance = aiData.BlendMaxDistance })
		if blendWithId > 0 then

			while true do

				-- Move to target
				Move({ Id = enemy.ObjectId, DestinationId = blendWithId, SuccessDistance = aiData.MoveSuccessDistance })

				-- Wait until within range
				enemy.AINotifyName = "WithinDistance"..enemy.ObjectId
				local timeout = aiData.AttackWhileMovingInterval
				if timeout == nil and aiData.AttackWhileMovingIntervalMin ~= nil and aiData.AttackWhileMovingIntervalMax ~= nil then
					timeout = RandomFloat(aiData.AttackWhileMovingIntervalMin, aiData.AttackWhileMovingIntervalMax)
				end
				NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = blendWithId, Distance = aiData.MoveSuccessDistance,
					StopsUnits = aiData.AIRequireUnitLineOfSight, StopsProjectiles = aiData.AIRequireProjectileLineOfSight,
					LineOfSightBuffer = aiData.AILineOfSightBuffer,
					LineOfSightEndBuffer = aiData.AILineOfSighEndBuffer,
					Notify = enemy.AINotifyName, Timeout = timeout })
				waitUntil( enemy.AINotifyName, enemy.AIThreadName )

				Stop({ Id = enemy.ObjectId })
				if _eventTimeoutRecord[enemy.AINotifyName] then
					LayDrop( enemy, aiData, currentRun )
				else
					-- Reached goal
					break
				end

				if not IsAlive({ Id = blendWithId }) then
					-- Target was killed
					blendWithId = GetClosestUnitOfType({ Id = enemy.ObjectId, DestinationNames = aiData.BlendWithNames, MinDistance = aiData.BlendMinDistance, Distance = aiData.BlendMaxDistance })
					if blendWithId == 0 then
						-- No other target to switch to
						break
					end
				end

			end

			wait( aiData.BlendInTime, enemy.AIThreadName )
		else
			-- No target found
			MoveToRandomLocation( enemy, enemy.ObjectId, aiData.AIWanderDistance, aiData.AIWanderDistanceMin )
			wait( 0.02, enemy.AIThreadName )
		end

		if TableLength( RequiredKillEnemies ) > 1 then
			-- Wait for player to come close
			enemy.AINotifyName = "WithinDistance"..enemy.ObjectId
			NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = GetTargetId( enemy, aiData ), Distance = aiData.AIRetreatDistance, Notify = enemy.AINotifyName, Timeout = RandomFloat( aiData.BlendTimeoutMin, aiData.BlendTimeoutMax ) })
			waitUntil( enemy.AINotifyName )
		end

		-- Lay drop
		LayDrop( enemy, aiData, currentRun )

		firstLoop = false

	end

end

function LayDrop( enemy, aiData, currentRun )

	local spawnGroupName = "Spawner"..enemy.ObjectId
	enemy.Spawns = enemy.Spawns or {}

	if aiData.MaxActiveSpawns == nil or NumAlive({ Name = spawnGroupName }) < aiData.MaxActiveSpawns then
		SetAnimation({ DestinationId = enemy.ObjectId, Name = aiData.PreLayDropAnimation })
		wait( aiData.PreAttackDuration, enemy.AIThreadName )

		local newEnemy = nil
		if aiData.SpawnDropAsUnit then
			newEnemy = DeepCopyTable( EnemyData[aiData.DropName] )
			newEnemy.ObjectId = SpawnUnit({ Name = aiData.DropName, Group = "Standing", DestinationId = enemy.ObjectId })
			SetupEnemyObject( newEnemy, CurrentRun )
		elseif aiData.SpawnDropAsConsumable then
			local consumableId = SpawnObstacle({ Name = aiData.DropName, DestinationId = enemy.ObjectId, Group = "Standing" })
			newEnemy = CreateConsumableItem( consumableId, aiData.DropName )
			ApplyUpwardForce({ Id = consumableId, Speed = RandomFloat( 500, 700 ) })
			ApplyForce({ Id = consumableId, Speed = RandomFloat( 75, 560 ), Angle = RandomFloat( 0, 360 ) })
		else
			newEnemy = DeepCopyTable( ObstacleData[aiData.DropName] )
			newEnemy.ObjectId = SpawnObstacle({ Name = aiData.DropName, Group = "Standing", DestinationId = enemy.ObjectId })
		end
		AddToGroup({ Id = newEnemy.ObjectId, Name = spawnGroupName })
		enemy.Spawns[newEnemy.ObjectId] = newEnemy
		SetAnimation({ DestinationId = enemy.ObjectId, Name = aiData.LayDropAnimation })

		if aiData.DropOffsetZ ~= nil then
			AdjustZLocation({ Id = newEnemy.ObjectId, Distance = aiData.DropOffsetZ })
		end
		if aiData.DropUpwardForce ~= nil then
			ApplyUpwardForce({ Id = newEnemy.ObjectId, Speed = aiData.DropUpwardForce })
		end
		if aiData.DropScaleInDuration ~= nil then
			SetScale({ Id = newEnemy.ObjectId, Fraction = 0.0, Duration = 0.0 })
			SetScale({ Id = newEnemy.ObjectId, Fraction = 1.0, Duration = aiData.DropScaleInDuration })
		end

	end
	wait( enemy.PostAttackDuration, enemy.AIThreadName )

end

function MineAI( enemy, currentRun )

	if enemy.TriggerDistance ~= nil then
		local enemyId = enemy.ObjectId
		enemy.AINotifyName = "WithinDistance"..enemyId
		NotifyWithinDistance({ Id = enemyId, DestinationId = currentRun.Hero.ObjectId, Distance = enemy.TriggerDistance, Notify = enemy.AINotifyName })
		waitUntil( enemy.AINotifyName )
	end

	ActivateFuse( enemy )
end

function PickupAI( enemy, weaponAIData, currentRun )
	weaponAIData = weaponAIData or enemy
	local pickupType = weaponAIData.AIPickupType
	local pickupTarget = nil
	local pickupRange = weaponAIData.AIPickupRange or 100
	enemy.Pickups = enemy.Pickups or 0
	--DebugPrint({ Text = "Picking up: "..pickupType })

	local eligibleTargets = GetIdsByType({ Name = pickupType })
	pickupTarget = GetRandomValue(eligibleTargets)

	local forceFailTime = nil
	if weaponAIData.PickupTimeAllowance ~= nil then
		forceFailTime = _worldTime + weaponAIData.PickupTimeAllowance
	end

	while IsAlive({ Id = pickupTarget }) and pickupTarget ~= nil do
		-- Move to target
		Move({ Id = enemy.ObjectId, DestinationId = pickupTarget, Mode = "Default" })

		if weaponAIData.MoveToTargetSound ~= nil then
			PlaySound({ Name = weaponAIData.MoveToTargetSound, Id = enemy.ObjectId })
		end
		if weaponAIData.MoveToTargetText ~= nil then
			thread( InCombatText, enemy.ObjectId, enemy.MoveToTargetText, 1.5 )
		end

		-- Wait until within range
		enemy.AINotifyName = "WithinDistance"..enemy.ObjectId

		NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = pickupTarget, Distance = pickupRange, Notify = enemy.AINotifyName, Timeout = 5.0 })
		waitUntil( enemy.AINotifyName )

		-- Check if it timed out and didn't reach the target
		local distanceToTarget = GetDistance({ Id = enemy.ObjectId, DestinationId = pickupTarget })
		if distanceToTarget > pickupRange then
			return false
		end

		-- Begin pick up
		local endTime = _worldTime + weaponAIData.AIPickupTime
		if IsAlive({ Id = pickupTarget }) then
			Stop({ Id = enemy.ObjectId })
			Shake({ Id = enemy.ObjectId, Distance = 3, Speed = 500, Duration = weaponAIData.AIPickupTime })
			Flash({ Id = enemy.ObjectId, Speed = 1.0, MinFraction = 0, MaxFraction = 0.8, Color = Color.White, Duration = weaponAIData.AIPickupTime, ExpireAfterCycle = true })
			if weaponAIData.BeginPickupSound ~= nil then
				PlaySound({ Name = weaponAIData.BeginPickupSound, Id = weaponAIData.ObjectId })
			end
			if weaponAIData.BeginPickupText ~= nil then
				thread( InCombatText, enemy.ObjectId, weaponAIData.PickupText, weaponAIData.AIPickupTime )
			end

			while _worldTime < endTime do
				if not IsAlive({ Id = pickupTarget }) then
					StopFlashing({ Id = enemy.ObjectId })
					return false
				end
				wait( 0.1, enemy.AIThreadName )
			end

			-- Pick up
			if IsAlive({ Id = pickupTarget }) then
				if weaponAIData.PickupSound ~= nil then
					PlaySound({ Name = weaponAIData.PickupSound, Id = enemy.ObjectId })
				end
				if weaponAIData.PickupText ~= nil then
					thread( InCombatText, enemy.ObjectId, weaponAIData.PickupText, 1.75 )
				end
				Flash({ Id = enemy.ObjectId, Speed = 0.65, MinFraction = 1.0, MaxFraction = 0, Color = Color.Gold, ExpireAfterCycle = true })
				Destroy({ Id = pickupTarget })

				ProcessPickup(enemy, pickupType)
				enemy.Pickups = enemy.Pickups + 1
				return true
			end
		end

		if forceFailTime ~= nil and _worldTime >= forceFailTime then
			return false
		end
	end

	return false
end

function ProcessPickup(enemy, pickupType)
	local pickupData = ObstacleData[pickupType] or ConsumableData[pickupType]
	if pickupData ~= nil and pickupData.AddWeaponOptionOnPickup ~= nil then
		table.insert(enemy.WeaponOptions, pickupData.AddWeaponOptionOnPickup)
	end
	if pickupData ~= nil and pickupData.AddEquipmentOnPickup ~= nil then
		table.insert(enemy.Equipment, pickupData.AddEquipmentOnPickup)
	end
	if pickupData ~= nil and pickupData.AddHealthBuffer ~= nil then
		if enemy.HealthBuffer == 0 then
			DoEnemyHealthBuffered( enemy )
			ArmorRestoredPresentation(enemy)
		end
		enemy.HealthBuffer = (enemy.HealthBuffer or 0) + pickupData.AddHealthBuffer
	end
end

function IsPickupAvailable(CurrentRun, enemy, pickupName)
	local pickupIds = GetIdsByType({ Name = pickupName })
	if IsEmpty(pickupIds) then
		return false
	end

	pickupData = ObstacleData[pickupName]
	if pickupData == nil then
		return true -- No restrictions
	end

	if pickupData.RequireNoHealthBuffer ~= nil and enemy.HealthBuffer > 0 then
		return false
	end

	return true
end

function HydraStageTransition1(boss, currentRun, aiStage)
	local bossId = boss.ObjectId
	if aiStage.TransitionAnimation then
		SetAnimation({ DestinationId = bossId, Name = aiStage.TransitionAnimation })
	end
	if aiStage.TransitionSound then
		PlaySound({ Name = aiStage.TransitionSound })
	end
	if aiStage.CombatText ~= nil then
		thread( InCombatText, bossId, aiStage.CombatText, 1.0 )
	end

	if aiStage.StageTransitionLines ~= nil and IsAlive({ Id = bossId }) then
		thread( PlayVoiceLines, aiStage.StageTransitionLines, nil, boss )
	end

	Move({ Id = boss.ObjectId, DestinationId = boss.ResetPositionId, Mode = "Default" })
	wait(aiStage.StartDelay or 4.0, boss.AIThreadName)
	AngleTowardTarget({ Id = boss.ObjectId, DestinationId = currentRun.Hero.ObjectId })

	SetAI( HydraHeadImmortalAI, boss, currentRun )
end

function HydraHeadImmortalAI( enemy, currentRun )
	-- Set weapon options
	local additionalWeapon = GetRandomValue(enemy.ExtraWeaponOptions)
	table.insert(enemy.WeaponOptions, additionalWeapon)

	while IsAIActive( enemy, currentRun ) do
		enemy.WeaponName = SelectWeapon( enemy )
		DebugAssert({ Condition = enemy.WeaponName ~= nil, Text = "Enemy has no weapon!" })
		table.insert(enemy.WeaponHistory, enemy.WeaponName)

		local weaponAIData = ShallowCopyTable(enemy.DefaultAIData) or enemy
		if WeaponData[enemy.WeaponName] ~= nil and WeaponData[enemy.WeaponName].AIData ~= nil then
			OverwriteTableKeys( weaponAIData, WeaponData[enemy.WeaponName].AIData)
		end
		weaponAIData.WeaponName = enemy.WeaponName

		local targetId = GetTargetId(enemy, weaponAIData)

		if not CanAttack({ Id = enemy.ObjectId }) then
			enemy.AINotifyName = "CanAttack"..enemy.ObjectId
			NotifyOnCanAttack({ Id = enemy.ObjectId, Notify = enemy.AINotifyName })
			waitUntil( enemy.AINotifyName )
		end

		if targetId ~= nil then
			-- Pre-Attack Movement
			if weaponAIData.RetreatBeforeAttack then
				Retreat(enemy, weaponAIData, targetId)
				wait( 0.05, enemy.AIThreadName )
			end

			-- Movement
			MoveWithinRange( enemy, weaponAIData.MoveToId or targetId, weaponAIData )

			-- Attack
			AttackOnce( enemy, currentRun, targetId, weaponAIData )

			-- Post-Attack Movement
			if weaponAIData.RetreatAfterAttack then
				Retreat(enemy, weaponAIData, targetId)
				wait( 0.05, enemy.AIThreadName )
			end
		else
			wait( 1.0, enemy.AIThreadName )
		end
	end
end

function HydraHeadAI( enemy, currentRun )
	-- Set weapon options
	local additionalWeapon = GetRandomValue( enemy.ExtraWeaponOptions )
	table.insert(enemy.WeaponOptions, additionalWeapon)
	SetAI( AttackerAI, enemy, currentRun )
end

function HydraSpawns(enemy, weaponAIData, currentRun)
	local hydraId = GetFirstValue(GetIdsByType({ Name = "HydraHeadImmortal" }))
	local spawnGroupName = "Spawner"..hydraId
	local spawnRadius = weaponAIData.SpawnRadius or 100
	for i=1, weaponAIData.SpawnCount do
		local spawnName = GetRandomValue( weaponAIData.SpawnOptions )

		local enemyData = EnemyData[spawnName]
		local newEnemy = DeepCopyTable( enemyData )
		newEnemy.SkipChallengeKillCounts = true

		local offsetX = RandomInt(-spawnRadius, spawnRadius)
		local offsetY = RandomInt(-spawnRadius, spawnRadius)
		newEnemy.ObjectId = SpawnUnit({ Name = spawnName, Group = "Standing", DestinationId = enemy.ObjectId, OffsetX = offsetX, OffsetY = offsetY, ForceToValidLocation = true })

		SetupEnemyObject( newEnemy, CurrentRun )
		AddToGroup({ Id = newEnemy.ObjectId, Name = spawnGroupName })
		newEnemy.SkipActiveCount = true

		wait( weaponAIData.SpawnInterval, RoomThreadName )
	end
end

function PowerUp( enemy, currentRun )
	enemy.PowerLevel = enemy.PowerLevel + 1

	SetScale({ Id = enemy.ObjectId, Fraction = 1 * (enemy.GrowthMultOnPowerUp * enemy.Pickups), Duration = 1.0 })
	if enemy.AIFireTicksMin ~= nil then
		enemy.AIFireTicksMin = enemy.AIFireTicksMin + 2
		enemy.AIFireTicksMax = enemy.AIFireTicksMax + 2
	end
	enemy.HealthMax = enemy.HealthMax * (enemy.HealthMultOnPowerUp * enemy.Pickups)
	SetLifeProperty({ Property = "Health", Value = enemy.HealthMax, DestinationId = enemy.ObjectId, DataValue = false })
	SetLifeProperty({ Property = "MaxHealth", Value = enemy.HealthMax, DestinationId = enemy.ObjectId })
	thread( UpdateHealthBar, enemy )
end

function Retreat( enemy, aiData, retreatFromId )
	local distanceBetween = GetDistance({ Id = enemy.ObjectId, DestinationId = retreatFromId })
	local retreatDistance = aiData.AIBufferDistance - distanceBetween
	local angleBetween = GetAngleBetween({ Id = retreatFromId, DestinationId = enemy.ObjectId})
	local retreatAngle = angleBetween + RandomFloat(-0.5, 0.5)
	local retreatOffset = CalcOffset( math.rad(retreatAngle), retreatDistance)

	local moveToId = SpawnObstacle({ Name = "InvisibleTarget", DestinationId = enemy.ObjectId, OffsetX = retreatOffset.X, OffsetY = retreatOffset.Y, Group = "Standing" })
	Move({ Id = enemy.ObjectId, DestinationId = moveToId })

	-- Wait until within range
	enemy.AINotifyName = "WithinDistance"..enemy.ObjectId
	NotifyWithinDistance({ Id = enemy.ObjectId, DestinationId = moveToId, Distance = 50, Notify = enemy.AINotifyName, Timeout = aiData.RetreatTimeout or 5.0 })
	waitUntil( enemy.AINotifyName, enemy.AIThreadName )

	Destroy({ Id = moveToId })
end

function HarpySpawns( enemy, weaponAIData, currentRun )
	SetInvulnerable({ Id = enemy.ObjectId })
	--CreateAnimation({ Name = "Invincibubble", DestinationId = enemy.ObjectId, Scale = 2.0 })

	local enemyId = enemy.ObjectId
	local spawnGroupName = "Spawner"..enemyId
	local spawnRadius = weaponAIData.SpawnRadius or 100
	for i=1, weaponAIData.SpawnCount do
		local spawnName = GetRandomValue(weaponAIData.SpawnOptions)

		local enemyData = EnemyData[spawnName]
		local newEnemy = DeepCopyTable( enemyData )
		newEnemy.SkipChallengeKillCounts = true

		local offsetX = RandomInt(-spawnRadius, spawnRadius)
		local offsetY = RandomInt(-spawnRadius, spawnRadius)
		newEnemy.ObjectId = SpawnUnit({ Name = spawnName, Group = "Standing", DestinationId = enemy.ObjectId, OffsetX = offsetX, OffsetY = offsetY, ForceToValidLocation = true })

		SetupEnemyObject( newEnemy, CurrentRun )
		AddToGroup({ Id = newEnemy.ObjectId, Name = spawnGroupName })
		newEnemy.SkipActiveCount = true

		wait( weaponAIData.SpawnInterval, RoomThreadName )
	end

	local spawnGroupIds = GetIds({ Name = spawnGroupName })
	if weaponAIData.HealInterval and weaponAIData.HealPerTick then
		while IsAlive({ Ids = spawnGroupIds }) do
			RunLifeMethod({ Id = enemy.ObjectId, Method = "Heal", Parameters = { weaponAIData.HealPerTick, "HarpySpawnHeal", true } })
			thread( UpdateHealthBar, enemy )
			wait( weaponAIData.HealInterval, RoomThreadName )
		end
	end

	SetVulnerable({ Id = enemy.ObjectId })
	StopAnimation({ Name = "Invincibubble", DestinationId = enemy.ObjectId })
end

-- Sets and runs an enemy's AIBehavior
function SetAI( newAI, enemy, currentRun )
	if enemy.DisableAIWhenReady then
		enemy.DisableAIWhenReady = false
		enemy.AIDisabled = true
		return
	end

	enemy.AIBehavior = newAI
	newAI( enemy, currentRun )
end

function GetTargetId( enemy, aiData )
	aiData = aiData or enemy
	if IsCharmed({ Id = enemy.ObjectId }) or aiData.TargetFriends then
		local eligibleIds = {}
		for enemyId, requiredKillEnemy in pairs( RequiredKillEnemies ) do
			if requiredKillEnemy ~= enemy then
				if aiData.IgnoreSelfType and requiredKillEnemy.Name == enemy.Name then
					--DebugPrint({ Text = "INGORE SELF TYPE" })
				elseif aiData.TargetWeak then
					if GetHealthFraction({ Id = enemyId }) < 1 then
						table.insert(eligibleIds, enemyId)
					end
				else
					table.insert(eligibleIds, enemyId)
				end
			end
		end
		local targetId = nil
		if aiData.TargetClosest then
			targetId = GetClosest({ Id = enemy.ObjectId, DestinationIds = eligibleIds, Distance = 1500, IgnoreHomingIneligible = true, IgnoreSelf = true })
		else
			targetId = GetRandomValue(eligibleIds)
		end

		return targetId
	elseif IsStealthed({ Id = CurrentRun.Hero.ObjectId }) then
		return nil
	end

	return CurrentRun.Hero.ObjectId
end

function StagedAI( enemy, currentRun )

	for k, aiStage in ipairs( enemy.AIStages ) do

		if aiStage.SelectRandomAIStage ~= nil then
			DebugAssert({ Condition = TableLength(enemy[aiStage.SelectRandomAIStage]) > 0, Text = "No more AI stages to choose from" })
			local newAIStage = RemoveRandomValue(enemy[aiStage.SelectRandomAIStage])
			OverwriteTableKeys(aiStage, newAIStage)
		end

		if aiStage.AIData ~= nil then
			enemy.AIEndHealthThreshold = nil
			enemy.AIEndWithSpawnedEncounter = nil
			OverwriteTableKeys( enemy, aiStage.AIData )
		end

		if aiStage.DisableRoomTraps then
			DisableRoomTraps( )
		end

		if aiStage.UnequipWeapons ~= nil then
			for k, weaponName in pairs(aiStage.UnequipWeapons) do
				RemoveValue(enemy.WeaponOptions, weaponName)
				UnequipWeapon({ Name = weaponName, DestinationId = enemy.ObjectId })
			end
		end

		if aiStage.EquipRandomWeapon ~= nil then
			for k, weaponName in pairs(aiStage.EquipRandomWeapon) do
				if Contains(enemy.WeaponOptions, weaponName) then
					table.remove(aiStage.EquipRandomWeapon, k)
				end
			end
			local weaponName = GetRandomValue( aiStage.EquipRandomWeapon )
			if weaponName ~= nil then
				table.insert(enemy.WeaponOptions, weaponName)
				enemy.WeaponName = weaponName
				EquipWeapon({ Name = weaponName, DestinationId = enemy.ObjectId })
			end
		end

		if aiStage.EnableRoomTraps then
			EnableRoomTraps()
		end

		if aiStage.NewVulnerability ~= nil then
			if aiStage.NewVulnerability then
				SetVulnerable({ Id = enemy.ObjectId })
				StopAnimation({ Name = "InvincibubbleLoop_Hydra", DestinationId = enemy.ObjectId })
			else
				SetInvulnerable({ Id = enemy.ObjectId })
				CreateAnimation({ Name = "InvincibubbleLoop_Hydra", DestinationId = enemy.ObjectId, Scale = 2.0, GroupName="FX_Standing_Add" })
			end
		end

		if aiStage.SpawnEncounter ~= nil then
			local encounter = DeepCopyTable( EncounterData[aiStage.SpawnEncounter] )
			enemy.SpawnedEncounter = encounter
			thread( StartEncounter, currentRun, currentRun.CurrentRoom, encounter )
		end

		-- Transistion
		local transitionFunctionName = aiStage.TransitionFunction
		if transitionFunctionName ~= nil then
			local transitionFunction = _G[transitionFunctionName]
			transitionFunction( enemy, currentRun, aiStage )
		end

		-- Regular AI
		local aiFunctionName = GetRandomValue( aiStage.RandomAIFunctionNames )
		if aiFunctionName ~= nil then
			local aiFunction = _G[aiFunctionName]
			SetAI( aiFunction, enemy, currentRun )
		end

		if aiStage.EnableRoomTraps then
			DisableRoomTraps()
		end
	end

end

function HasTarget( enemy )

	if IsCharmed({ Id = enemy.ObjectId }) then
		local closestEnemyId = GetClosest({ Id = enemy.ObjectId, DestinationName = "EnemyTeam", Distance = 1500, IgnoreHomingIneligible = true, IgnoreSelf = true })
		if closestEnemyId == 0 then
			return false
		end
	else
		if IsStealthed({ Id = CurrentRun.Hero.ObjectId }) then
			return false
		end
	end

	return true
end

function IsAIActive( enemy, currentRun )

	if currentRun.Hero.IsDead then
		-- Immediately cut on hero death
		return false
	end

	if enemy.DisableAIWhenReady then
		enemy.AIDisabled = true
		enemy.DisableAIWhenReady = false
		return false
	end

	if not IsAlive({ Id = enemy.ObjectId }) then
		return false
	end

	if enemy.AIEndHealthThreshold ~= nil and GetHealthFraction({ Id = enemy.ObjectId }) < enemy.AIEndHealthThreshold then
		return false
	end

	if enemy.AIEndWithSpawnedEncounter ~= nil and enemy.SpawnedEncounter.Completed then
		return false
	end

	if enemy.AIDisabled then
		return false
	end

	return true

end

function NumAttacksSinceWeapon( enemy, weaponName )

	if weaponName == nil or enemy == nil or enemy.WeaponHistory == nil then
		return -1
	end

	if enemy.WeaponName == weaponName then
		return 0
	end

	local numAttacks = 1
	for i = #enemy.WeaponHistory, 1, -1 do
		local prevWeapon = enemy.WeaponHistory[i]
		if prevWeapon == weaponName then
			return numAttacks
		end
		numAttacks = numAttacks + 1
	end

	-- Never seen
	return -1
end

function NumConsecutiveUses( enemy, weaponName )
	if weaponName == nil or enemy == nil or enemy.WeaponHistory == nil then
		return -1
	end

	local numAttacks = 0
	for i = #enemy.WeaponHistory, 1, -1 do
		local prevWeapon = enemy.WeaponHistory[i]
		if prevWeapon == weaponName then
			numAttacks = numAttacks + 1
		else
			return numAttacks
		end
	end
	return numAttacks
end
