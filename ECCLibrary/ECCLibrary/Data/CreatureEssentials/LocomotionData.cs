namespace ECCLibrary.Data;

/// <summary>
/// Contains data pertaining to creating the <see cref="Locomotion"/> component.
/// </summary>
public class LocomotionData
{
    /// <summary>
    /// How fast this creature accelerates while swimming in m/s/s. A value of 10f is used for most creatures, but 12f is used for the Reaper Leviathan &#38; Sea Dragon.
    /// </summary>
    public float maxAcceleration;
    /// <summary>
    /// Rotation speed when turning left/right. Generally has a value of 0.6f. Sometimes (but not always) has smaller values with larger creatures.
    /// </summary>
    public float forwardRotationSpeed;
    /// <summary>
    /// Rotation speed when turning up/down. Generally has a value of 3f, with few exceptions.
    /// </summary>
    public float upRotationSpeed;
    /// <summary>
    /// Determines how the creature's existing velocity affects its rotation, in the range [0f, 1.0f].
    /// The most common factor is 0.5f.
    /// Lower values (~0.3) are generally used for smaller creatures, which correspond to more 'drifty' motion.
    /// </summary>
    /// <remarks>
    /// Drift corresponds to how much the creature's existing velocity affects its target rotation.
    /// With a value of 0, the creature struggles to rotate. With a value of 1, the creature will not have any drift.  
    /// </remarks>
    public float driftFactor;
    /// <summary>
    /// If true, this creature will not be able to look upwards/downwards (rotation about X axis will always be 0).
    /// </summary>
    public bool freezeHorizontalRotation;
    /// <summary>
    /// If enabled, the creature can move (swim and/or walk) above water.
    /// </summary>
    public bool canMoveAboveWater;
    /// <summary>
    /// Typically enabled for most land creatures.
    /// </summary>
    public bool canWalkOnSurface;

    /// <summary>
    /// Contains data pertaining to creating the <see cref="Locomotion"/> component.
    /// </summary>
    /// <param name="maxAcceleration">How fast this creature accelerates while swimming in m/s/s. A value of 10f is used for most creatures, but 12f is used for the Reaper Leviathan &#38; Sea Dragon.</param>
    /// <param name="forwardRotationSpeed">Rotation speed when turning left/right. Generally has a value of 0.6f. Sometimes (but not always) has smaller values with larger creatures.</param>
    /// <param name="upRotationSpeed">Rotation speed when turning up/down. Generally has a value of 3f, with few exceptions.</param>
    /// <param name="driftFactor">Drift corresponds to how much the creature's existing velocity affects its target rotation. Valid values are in the range [0f, 1.0f]. The most common factor is 0.5f, while lower values (~0.3) are generally used for smaller creatures. With a value of 0, the creature struggles to rotate. With a value of 1, the creature will not have any drift.</param>
    /// <param name="freezeHorizontalRotation">If true, this creature will not be able to look upwards/downwards (rotation about X axis will always be 0).</param>
    /// <param name="canMoveAboveWater">If enabled, the creature can move (swim and/or walk) above water.</param>
    /// <param name="canWalkOnSurface">Typically enabled for most land creatures.</param>
    public LocomotionData(float maxAcceleration = 10f, float forwardRotationSpeed = 0.6f, float upRotationSpeed = 3f, float driftFactor = 0.5f, bool freezeHorizontalRotation = false, bool canMoveAboveWater = false, bool canWalkOnSurface = false)
    {
        this.maxAcceleration = maxAcceleration;
        this.forwardRotationSpeed = forwardRotationSpeed;
        this.upRotationSpeed = upRotationSpeed;
        this.driftFactor = driftFactor;
        this.freezeHorizontalRotation = freezeHorizontalRotation;
        this.canMoveAboveWater = canMoveAboveWater;
        this.canWalkOnSurface = canWalkOnSurface;
    }
}
