---
external help file: PnP.PowerShell.dll-Help.xml
Module Name: PnP.PowerShell
online version: https://pnp.github.io/powershell/cmdlets/Get-PnPAgent.html
schema: 2.0.0
title: Get-PnPAgent
---

# Get-PnPAgent

## SYNOPSIS
Returns all agent users from Microsoft Entra ID.

## SYNTAX

## DESCRIPTION
Retrieves all users of type `microsoft.graph.agentUser` by calling the Microsoft Graph endpoint `v1.0/users/microsoft.graph.agentUser`.

## EXAMPLES

### EXAMPLE 1


Returns all agent users in the tenant.

## PARAMETERS

This cmdlet has no parameters.

## OUTPUTS
### PnP.PowerShell.Commands.Model.EntraID.AgentUser

## NOTES
Required Microsoft Graph permissions (delegated or application), at least one of:

- `Directory.Read.All`
- `Directory.ReadWrite.All`
- `User.Read.All`
- `User.ReadWrite.All`

## RELATED LINKS
[https://learn.microsoft.com/en-us/graph/api/agentuser-list?view=graph-rest-1.0&tabs=http](https://learn.microsoft.com/en-us/graph/api/agentuser-list?view=graph-rest-1.0&tabs=http)