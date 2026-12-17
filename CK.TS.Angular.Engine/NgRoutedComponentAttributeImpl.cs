using CK.Core;
using CK.Setup;
using System;
using System.Runtime.CompilerServices;

namespace CK.TS.Angular.Engine;

/// <summary>
/// Implements <see cref="NgRoutedComponentAttribute"/>.
/// </summary>
[ReaDI]
public class NgRoutedComponentAttributeImpl : NgComponentAttributeImpl
{
    /// <summary>
    /// Checks the decorated type (a NgRoutedComponent) and its target component (a NgComponent).
    /// </summary>
    /// <param name="monitor">The monitor to use.</param>
    /// <returns>True on success, false on error.</returns>
    protected override bool OnInitialized( IActivityMonitor monitor )
    {
        bool success = base.OnInitialized( monitor );
        var type = DecoratedType;
        if( !typeof( INgRoutedComponent ).IsAssignableFrom( type ) )
        {
            monitor.Error( $"[NgRoutedComponent] can only decorate a NgRoutedComponent: '{type:N}' is not a NgRoutedComponent." );
            success = false;
        }
        if( !typeof( INgComponent ).IsAssignableFrom( Attribute.TargetComponent ) )
        {
            monitor.Error( $"[NgRoutedComponent] on '{type:C}': TargetRoutedComponent = typeof({Attribute.TargetComponent:C}) is not a NgComponent." );
            success = false;
        }
        return success;
    }

    /// <summary>
    /// Gets the attribute.
    /// </summary>
    public new NgRoutedComponentAttribute Attribute => Unsafe.As<NgRoutedComponentAttribute>( base.Attribute );

    /// <summary>
    /// Gets the route to register under the <see cref="NgRoutedComponentAttribute.TargetComponent"/>.
    /// </summary>
    public string Route => Attribute.Route ?? FileComponentName;
}
