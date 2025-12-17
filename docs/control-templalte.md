control
template
control template

control template
 XAML

contentcontrol
contentTemplate
Data template

data template
XAML

for visualstate groups, each group can have one state active at any time

having multiple groups, we may have multiple states active at the same time

within a group, you can only have one visual state active, and WPF handles all the transitions between these states. And so one thing you can notice, if we look at the MouseOver state is that it's using a storyboard and then different kinds of animations. And this is really the power of the Visual State Manager, is that it executes storyboards and animations. And so if you're using lots of animation in the style and design of your controls, the Visual State Manager is really a must-have.


 And so one thing to note about using the Visual State Manager is a storyboard, when you put any kind of resource in it, so here we have dynamic resources for our MouseOver colors, as soon as they go into the storyboard, they get frozen at runtime. So even though we physically swapped out the resource dictionaries, the values in the storyboard were frozen, and they will not change.

 we can use storyboard animation visibility to resolve above issue


visual state manager is useful for managing animations and transitions between visual states

storyboards freeeze xaml resources and won't react to theme changes

We also learned that rarely, in some cases, a control may require using the Visual State Manager and may not have the properties we need to use triggers. However, the good news is that for most controls, using triggers to react to control property changes works just fine. As a matter of fact, most of Microsoft's control templates extracted with Blend only use triggers, and triggers are fast and simple to work with.


In control templates, you might run into XAML elements with a name that starts with PART_ in all caps, in this example, PART_ContentHost. Some controls require that specific XAML elements exist in the template so they can wire up events, read properties, or manipulate the element directly in code. This is done through a naming convention that starts with PART_ in all caps. And while this is the preferred way of doing it, not all control vendors follow the convention consistently, so it's important to check any available documentation or source code if it's available to make sure that you don't break a control's functionality by accidently renaming or removing a required template part.

templatebinding markup extension
designed for simple one-way binding of control properties in your control template
; For anything else, we need to use a regular binding instead

``` xaml

<CheckBox IsChecked="{Binding IsChecked, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}"/>
```
RelativeSource TemplatedParent
use for anything other a simple one-way binding in control templates, such as two-way bindings or value converters, triggers, etc.

inline VS. External template

style
Control Template



control template B
control template A 

style
default A
triggers B

Most of the time when you extract a control template, you'll get a style, and the control template will be defined inline using the XAML expanded property syntax. For small control templates, this really isn't a big deal, but all the XAML code is combined together in a big block. On the other hand, an external control template sits outside the style as its own named resource, which gives us the flexibility of having multiple control templates, and these can be set using triggers. We can also set a default control template for the style and then swap out to a different template based on a trigger. The key is flexibility, and some WPF controls do this, which we'll see coming up. I've found that keeping control templates external to the style is a good way of keeping my XAML clean and organized.

static resource 
resouce is resoved at compile time and cannot change at runtime
can be used with any property value
performance is better than dynamic resource(subjective)
can only look back when resolving references in the resource tree

dynamic resource
resource is resolved at runtime and can change dynamiclly at runtime
can only be used with dependency properties
loading performance benefits with large resoures
can look forward and backward when resolving references in the resource tree

Finally, static resources can only look back in the tree when resolving references, which means you need to pay extra attention to how resources are ordered in resource dictionaries and the order in which the resource dictionaries are merged together. While dynamic resources look forward and back in the tree to resolve their references, this gives us more flexibility. 

Runtime Theme Switching
Swapping sets of resources at runtime via 
code
    Clear and reload one or more resource 
    dictionaries
        - Brute force method
        - Can cause UI visual and state issues
    Dynamically change individual resources 
        - More targeted
        - More flexible
        - UI updates almost instantly

Corner radius problem
Button control does not have a corner radius property

we could create a custom button control that derives from Button and add a corner radius property.

that's a lot of work.

attached properties can solve this problem easily.

special dependency properties that can be attached to any element

 We can extend the functionality of existing controls by using attached properties in our custom styles and control templates, and attached properties give us additional API to expose to developers, which gives them hooks to customize controls even further.

There's a lot that you can do with attached properties to extend control styles, and by calling code in the property changed handler, you add new behaviors to controls.

 The problem with FocusVisual is that it's inconsistent and sometimes can be overridden by other visual states, and we want to have a consistent keyboard focus, so we'll be removing this and replacing it with our own.


Traditional Value Converters
Have to be defined as XAML resources 
before they can be used;
Have limited flexibility with a single input 
parameter

By deriving our value converters from 
MarkupExtension, we get ease of use and 
flexibility!
No longer have to be defined as XAML 
resources before they can be used
Can create an API to pass in named and 
strong-typed properties
We can create flexible and multi-use 
converters!