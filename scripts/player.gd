extends CharacterBody2D

@export var gravity = 900
@export var jetpack_force = -400

var lives = 3

func _physics_process(delta):

	# GRAVEDAD
	velocity.y += gravity * delta

	# INPUT DEL JUGADOR
	if Input.is_action_pressed("ui_accept"):
		velocity.y = jetpack_force

	move_and_slide()

func take_damage():

	lives -= 1

	if lives <= 0:
		get_tree().change_scene_to_file("res://game_over.tscn")
