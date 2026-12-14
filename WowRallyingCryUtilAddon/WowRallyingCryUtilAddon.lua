local TARGET_BUFF_NAME = "Rallying Cry of the Dragonslayer"
local SIGNAL_SOUND = "Interface\\AddOns\\WowRallyingCryUtilAddon\\WowRallyingCryUtilSignal.wav"

local function AddMessage(message)
	if DEFAULT_CHAT_FRAME then
		DEFAULT_CHAT_FRAME:AddMessage("|cff33ff99WoW Rallying Cry Util:|r " .. message)
	end
end

local function isSecretValue(value)
	if type(issecretvalue) ~= "function" then
		return false
	end

	local success, result = pcall(issecretvalue, value)
	return not success or result == true
end

local function GetDisplaySpellId(aura)
	if isSecretValue(aura.spellId) then
		return "unknown"
	end
	return tostring(aura.spellId)
end

local function PlaySignal(aura, isRefresh)
	local tag = isRefresh and "refreshed" or "applied"
	local auraName = tostring(aura.name)
	local spellId = GetDisplaySpellId(aura)
	local success, played = pcall(PlaySoundFile, SIGNAL_SOUND, "Master")
	if success and played then
		AddMessage(auraName .. " " .. tag .. "; played the signal sound. (ID: " .. spellId .. ")")
	else
		local errorMessage = success and "the sound file could not be played" or tostring(played)
		AddMessage("Detected " .. auraName .. " but could not play the signal sound: " .. errorMessage)
	end
end

SlashCmdList = SlashCmdList or {}

SLASH_WOWRALLYINGCRYUTIL1 = "/wrctest"
SlashCmdList["WOWRALLYINGCRYUTIL"] = function()
	local success, played = pcall(PlaySoundFile, SIGNAL_SOUND, "Master")
	if success and played then
		AddMessage("Played the addon signal sound.")
	else
		local errorMessage = success and "the sound file could not be played" or tostring(played)
		AddMessage("Could not play signal sound: " .. errorMessage)
	end
end

local function FindTargetBuff()
	if not C_UnitAuras or not C_UnitAuras.GetAuraDataByIndex then
		return nil, "Aura enumeration is not available in this client."
	end

	for index = 1, 255 do
		local success, aura = pcall(C_UnitAuras.GetAuraDataByIndex, "player", index, "HELPFUL")
		if not success then
			return nil, "Could not read player auras: " .. tostring(aura)
		end
		if not aura then
			return false
		end
		if not isSecretValue(aura) and not isSecretValue(aura.name) and aura.name == TARGET_BUFF_NAME then
			return aura
		end
	end

	return false
end

local function ScanPlayerBuffs(playIfActive)
	local aura, errorMessage = FindTargetBuff()
	if aura then
		AddMessage("Configured buff is active: " .. TARGET_BUFF_NAME .. " (ID: " .. GetDisplaySpellId(aura) .. ").")
		if playIfActive then
			PlaySignal(aura, false)
		end
	elseif aura == false then
		AddMessage("Configured buff is not active: " .. TARGET_BUFF_NAME .. ".")
	else
		AddMessage("Could not check configured buff: " .. tostring(errorMessage))
	end
end

SLASH_WOWRALLYINGCRYSPELL1 = "/wrcspell"
SlashCmdList["WOWRALLYINGCRYSPELL"] = function(buffName)
	if not buffName or buffName == "" then
		AddMessage("Current target buff: " .. TARGET_BUFF_NAME .. ". Set one with /wrcspell Exact Buff Name.")
		return
	end

	TARGET_BUFF_NAME = buffName
	AddMessage("Target buff set to: " .. TARGET_BUFF_NAME .. ".")
	ScanPlayerBuffs(true)
end

SLASH_WOWRALLYINGCRYSCAN1 = "/wrcscan"
SLASH_WOWRALLYINGCRYSCAN2 = "/wrccheck"
SlashCmdList["WOWRALLYINGCRYSCAN"] = function()
	ScanPlayerBuffs(false)
end

SLASH_WOWRALLYINGCRYUTILSTATUS1 = "/wrcstatus"
SLASH_WOWRALLYINGCRYUTILSTATUS2 = "/wrc"
SlashCmdList["WOWRALLYINGCRYUTILSTATUS"] = function()
	AddMessage("Addon loaded. Current target buff: " .. TARGET_BUFF_NAME .. ". Check it with /wrcscan or /wrccheck; set it with /wrcspell Exact Buff Name.")
end

AddMessage("Slash commands registered: /wrc, /wrctest, /wrcscan, /wrccheck, /wrcspell, /wrcstatus.")

local frame = CreateFrame("Frame")
local eventRegistered, eventError = pcall(frame.RegisterEvent, frame, "UNIT_AURA")
if not eventRegistered then
	AddMessage("Could not register UNIT_AURA: " .. tostring(eventError))
end
frame:SetScript("OnEvent", function(_, _, unit, updateInfo)
	if unit ~= "player" or not updateInfo or isSecretValue(updateInfo) then
		return
	end

	local success, errorMessage = pcall(function()
		if updateInfo.addedAuras and not isSecretValue(updateInfo.addedAuras) then
			for _, aura in ipairs(updateInfo.addedAuras) do
				if not isSecretValue(aura) and not isSecretValue(aura.name) and aura.name == TARGET_BUFF_NAME then
					PlaySignal(aura, false)
				end
			end
		end

		if updateInfo.updatedAuraInstanceIDs and not isSecretValue(updateInfo.updatedAuraInstanceIDs) then
			for _, auraInstanceID in ipairs(updateInfo.updatedAuraInstanceIDs) do
				if not isSecretValue(auraInstanceID) and C_UnitAuras and C_UnitAuras.GetAuraDataByAuraInstanceID then
					local auraSuccess, aura = pcall(C_UnitAuras.GetAuraDataByAuraInstanceID, "player", auraInstanceID)
					if auraSuccess and aura and not isSecretValue(aura) and not isSecretValue(aura.name) and aura.name == TARGET_BUFF_NAME then
						PlaySignal(aura, true)
					end
				end
			end
		end
	end)
	if not success then
		AddMessage("Could not process aura update: " .. tostring(errorMessage))
	end
end)

local loadedFrame = CreateFrame("Frame")
loadedFrame:SetScript("OnEvent", function(self, event, addonName)
	if addonName == "WowRallyingCryUtilAddon" then
		AddMessage("Addon loaded. Use /wrcstatus to check the current target.")
		self:UnregisterEvent("ADDON_LOADED")
	end
end)
local registered, registerError = pcall(loadedFrame.RegisterEvent, loadedFrame, "ADDON_LOADED")
if not registered then
	AddMessage("Could not register ADDON_LOADED confirmation: " .. tostring(registerError))
end
